namespace TTRPGAgentSystem.Infrastructure.LLM;

/// <summary>
/// Interface for Google Gemini API client for LLM interactions.
/// Compatible with IAnthropicClient interface for drop-in replacement.
/// </summary>
public interface IGeminiClient
{
    /// <summary>
    /// Sends a prompt to the Gemini API and returns the response.
    /// </summary>
    /// <param name="prompt">The prompt text to send.</param>
    /// <param name="options">Optional parameters for the API call.</param>
    /// <returns>The LLM response text.</returns>
    Task<string> SendPromptAsync(string prompt, Dictionary<string, object>? options = null);
}

