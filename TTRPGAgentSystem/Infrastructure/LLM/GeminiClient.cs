using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace TTRPGAgentSystem.Infrastructure.LLM;

/// <summary>
/// Google Gemini API client implementation for LLM interactions.
/// Uses the free tier API with public API key.
/// </summary>
public class GeminiClient : IAnthropicClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly ILogger<GeminiClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initializes a new instance of the GeminiClient class.
    /// </summary>
    /// <param name="httpClient">HTTP client for API calls.</param>
    /// <param name="configuration">Configuration for API key and model settings.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public GeminiClient(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _apiKey = configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Gemini:ApiKey not configured");
        _model = configuration["Gemini:Model"] ?? "gemini-1.5-flash";
        _jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        // Set up HTTP client base address
        _httpClient.BaseAddress = new Uri("https://generativelanguage.googleapis.com/v1beta/");
    }

    /// <summary>
    /// Sends a prompt to the Gemini API and returns the response.
    /// </summary>
    /// <param name="prompt">The prompt text to send.</param>
    /// <param name="options">Optional parameters for the API call.</param>
    /// <returns>The LLM response text.</returns>
    public async Task<string> SendPromptAsync(string prompt, Dictionary<string, object>? options = null)
    {
        var maxOutputTokens = options?.ContainsKey("max_tokens") == true 
            ? (int)options["max_tokens"] 
            : 4096;

        // Gemini API request format
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                maxOutputTokens = maxOutputTokens,
                temperature = 0.7
            }
        };

        var json = JsonSerializer.Serialize(requestBody, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Build URL with API key as query parameter
        var url = $"models/{_model}:generateContent?key={_apiKey}";

        _logger.LogDebug("Sending prompt to Gemini API (length: {Length}, model: {Model})", prompt.Length, _model);

        try
        {
            var response = await _httpClient.PostAsync(url, content);
            
            // Check for API key authentication errors before processing response
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Gemini API returned status {StatusCode}: {ErrorBody}", 
                    response.StatusCode, errorBody);

                // Check for API key related errors
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _logger.LogError(
                        "Gemini API returned 401 Unauthorized. This typically indicates an invalid or missing API key. " +
                        "Please check your Gemini:ApiKey configuration in appsettings.json. " +
                        "Get a free API key at https://makersuite.google.com/app/apikey. " +
                        "Error response: {ErrorBody}", errorBody);
                    throw new InvalidOperationException(
                        "Invalid Gemini API key. Please check your Gemini:ApiKey configuration in appsettings.json. " +
                        $"Get a free API key at https://makersuite.google.com/app/apikey. API returned: {errorBody}");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    _logger.LogError(
                        "Gemini API returned 403 Forbidden. This may indicate insufficient API key permissions or an invalid key. " +
                        "Error response: {ErrorBody}", errorBody);
                    throw new InvalidOperationException(
                        "Gemini API key does not have sufficient permissions or is invalid. " +
                        $"API returned: {errorBody}");
                }

                // Try to parse error response for more details
                try
                {
                    var errorResponse = JsonSerializer.Deserialize<GeminiErrorResponse>(errorBody, _jsonOptions);
                    if (errorResponse?.Error != null)
                    {
                        _logger.LogError(
                            "Gemini API error: Code={ErrorCode}, Message={ErrorMessage}, Status={Status}", 
                            errorResponse.Error.Code, errorResponse.Error.Message, errorResponse.Error.Status);
                        
                        // Check for specific API key error types
                        if (errorResponse.Error.Message?.Contains("API key", StringComparison.OrdinalIgnoreCase) == true ||
                            errorResponse.Error.Message?.Contains("authentication", StringComparison.OrdinalIgnoreCase) == true ||
                            errorResponse.Error.Status?.Contains("UNAUTHENTICATED", StringComparison.OrdinalIgnoreCase) == true)
                        {
                            throw new InvalidOperationException(
                                $"Gemini API authentication error: {errorResponse.Error.Message}. " +
                                "Please check your Gemini:ApiKey configuration in appsettings.json. " +
                                "Get a free API key at https://makersuite.google.com/app/apikey.");
                        }
                    }
                }
                catch (JsonException)
                {
                    // If we can't parse the error response, continue with generic error handling
                }

                response.EnsureSuccessStatusCode(); // This will throw with the status code
            }

            var responseBody = await response.Content.ReadFromJsonAsync<GeminiResponse>(_jsonOptions);
            
            if (responseBody?.Candidates == null || responseBody.Candidates.Length == 0)
            {
                _logger.LogWarning("Empty response from Gemini API");
                throw new InvalidOperationException("Empty response from Gemini API");
            }

            // Extract text from first candidate's content parts
            // Gemini may return multiple parts, so we need to concatenate all text parts
            var firstCandidate = responseBody.Candidates[0];
            var textParts = firstCandidate.Content?.Parts?
                .Where(p => !string.IsNullOrEmpty(p.Text))
                .Select(p => p.Text!)
                .ToList() ?? new List<string>();

            if (textParts.Count == 0)
            {
                _logger.LogWarning("No text content in Gemini API response");
                throw new InvalidOperationException("No text content in Gemini API response");
            }

            // Concatenate all text parts to get the complete response
            var textContent = string.Join("", textParts);

            _logger.LogDebug("Received response from Gemini API (length: {Length}, parts: {PartCount})", 
                textContent.Length, textParts.Count);
            return textContent;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling Gemini API: {Message}", ex.Message);
            throw;
        }
        catch (InvalidOperationException)
        {
            // Re-throw InvalidOperationException as-is (already logged)
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling Gemini API: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Response model for Gemini API.
    /// </summary>
    private class GeminiResponse
    {
        public GeminiCandidate[]? Candidates { get; set; }
    }

    /// <summary>
    /// Candidate model for Gemini API response.
    /// </summary>
    private class GeminiCandidate
    {
        public GeminiContent? Content { get; set; }
    }

    /// <summary>
    /// Content model for Gemini API candidate.
    /// </summary>
    private class GeminiContent
    {
        public GeminiPart[]? Parts { get; set; }
    }

    /// <summary>
    /// Part model for Gemini API content.
    /// </summary>
    private class GeminiPart
    {
        public string? Text { get; set; }
    }

    /// <summary>
    /// Error response model for Gemini API.
    /// </summary>
    private class GeminiErrorResponse
    {
        public GeminiError? Error { get; set; }
    }

    /// <summary>
    /// Error details model for Gemini API error responses.
    /// </summary>
    private class GeminiError
    {
        public int? Code { get; set; }
        public string? Message { get; set; }
        public string? Status { get; set; }
    }
}

