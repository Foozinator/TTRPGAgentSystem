namespace TTRPGAgentSystem.Infrastructure.LLM;

/// <summary>
/// Interface for Anthropic API client for LLM interactions.
/// </summary>
public interface IAnthropicClient
{
    /// <summary>
    /// Sends a prompt to the Anthropic API and returns the response.
    /// </summary>
    /// <param name="prompt">The prompt text to send.</param>
    /// <param name="options">Optional parameters for the API call.</param>
    /// <returns>The LLM response text.</returns>
    Task<string> SendPromptAsync(string prompt, Dictionary<string, object>? options = null);
}

