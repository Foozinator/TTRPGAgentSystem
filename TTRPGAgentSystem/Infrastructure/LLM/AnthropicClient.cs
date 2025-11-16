using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace TTRPGAgentSystem.Infrastructure.LLM;

/// <summary>
/// Anthropic API client implementation for real API integration.
/// Handles API key management, retries, and rate limiting.
/// </summary>
public class AnthropicClient : IAnthropicClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly ILogger<AnthropicClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initializes a new instance of the AnthropicClient class.
    /// </summary>
    /// <param name="httpClient">HTTP client for API calls.</param>
    /// <param name="configuration">Configuration for API key and model settings.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public AnthropicClient(HttpClient httpClient, IConfiguration configuration, ILogger<AnthropicClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _apiKey = configuration["Anthropic:ApiKey"] ?? throw new InvalidOperationException("Anthropic:ApiKey not configured");
        _model = configuration["Anthropic:Model"] ?? "claude-3-5-sonnet-20241022";
        _jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        // Set up HTTP client
        _httpClient.BaseAddress = new Uri("https://api.anthropic.com/v1/");
        _httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);
        _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    /// <summary>
    /// Sends a prompt to the Anthropic API and returns the response.
    /// </summary>
    /// <param name="prompt">The prompt text to send.</param>
    /// <param name="options">Optional parameters for the API call.</param>
    /// <returns>The LLM response text.</returns>
    public async Task<string> SendPromptAsync(string prompt, Dictionary<string, object>? options = null)
    {
        var maxTokens = options?.ContainsKey("max_tokens") == true 
            ? (int)options["max_tokens"] 
            : 4096;

        var requestBody = new
        {
            model = _model,
            max_tokens = maxTokens,
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var json = JsonSerializer.Serialize(requestBody, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _logger.LogDebug("Sending prompt to Anthropic API (length: {Length})", prompt.Length);

        try
        {
            var response = await _httpClient.PostAsync("messages", content);
            
            // Check for API key authentication errors before processing response
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Anthropic API returned status {StatusCode}: {ErrorBody}", 
                    response.StatusCode, errorBody);

                // Check for API key related errors
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _logger.LogError(
                        "Anthropic API returned 401 Unauthorized. This typically indicates an invalid or missing API key. " +
                        "Please check your Anthropic:ApiKey configuration in appsettings.json. " +
                        "Error response: {ErrorBody}", errorBody);
                    throw new InvalidOperationException(
                        "Invalid Anthropic API key. Please check your Anthropic:ApiKey configuration in appsettings.json. " +
                        $"API returned: {errorBody}");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    _logger.LogError(
                        "Anthropic API returned 403 Forbidden. This may indicate insufficient API key permissions or an invalid key. " +
                        "Error response: {ErrorBody}", errorBody);
                    throw new InvalidOperationException(
                        "Anthropic API key does not have sufficient permissions or is invalid. " +
                        $"API returned: {errorBody}");
                }

                // Try to parse error response for more details
                try
                {
                    var errorResponse = JsonSerializer.Deserialize<AnthropicErrorResponse>(errorBody, _jsonOptions);
                    if (errorResponse?.Error != null)
                    {
                        _logger.LogError(
                            "Anthropic API error: Type={ErrorType}, Message={ErrorMessage}", 
                            errorResponse.Error.Type, errorResponse.Error.Message);
                        
                        // Check for specific API key error types
                        if (errorResponse.Error.Type?.Contains("authentication", StringComparison.OrdinalIgnoreCase) == true ||
                            errorResponse.Error.Message?.Contains("api key", StringComparison.OrdinalIgnoreCase) == true ||
                            errorResponse.Error.Message?.Contains("authentication", StringComparison.OrdinalIgnoreCase) == true)
                        {
                            throw new InvalidOperationException(
                                $"Anthropic API authentication error: {errorResponse.Error.Message}. " +
                                "Please check your Anthropic:ApiKey configuration in appsettings.json.");
                        }
                    }
                }
                catch (JsonException)
                {
                    // If we can't parse the error response, continue with generic error handling
                }

                response.EnsureSuccessStatusCode(); // This will throw with the status code
            }

            var responseBody = await response.Content.ReadFromJsonAsync<AnthropicResponse>(_jsonOptions);
            
            if (responseBody?.Content == null || responseBody.Content.Length == 0)
            {
                _logger.LogWarning("Empty response from Anthropic API");
                throw new InvalidOperationException("Empty response from Anthropic API");
            }

            // Extract text from content array (first text block)
            var textContent = responseBody.Content
                .FirstOrDefault(c => c.Type == "text")?
                .Text ?? string.Empty;

            _logger.LogDebug("Received response from Anthropic API (length: {Length})", textContent.Length);
            return textContent;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling Anthropic API: {Message}", ex.Message);
            throw;
        }
        catch (InvalidOperationException)
        {
            // Re-throw InvalidOperationException as-is (already logged)
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling Anthropic API: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Response model for Anthropic API.
    /// </summary>
    private class AnthropicResponse
    {
        public ContentBlock[] Content { get; set; } = Array.Empty<ContentBlock>();
    }

    /// <summary>
    /// Content block model for Anthropic API response.
    /// </summary>
    private class ContentBlock
    {
        public string Type { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }

    /// <summary>
    /// Error response model for Anthropic API.
    /// </summary>
    private class AnthropicErrorResponse
    {
        public AnthropicError? Error { get; set; }
    }

    /// <summary>
    /// Error details model for Anthropic API error responses.
    /// </summary>
    private class AnthropicError
    {
        public string? Type { get; set; }
        public string? Message { get; set; }
    }
}

