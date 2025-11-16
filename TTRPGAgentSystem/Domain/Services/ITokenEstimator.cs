using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Interface for estimating token counts in text and messages.
/// </summary>
public interface ITokenEstimator
{
    /// <summary>
    /// Estimates the approximate token count for a given text string.
    /// </summary>
    /// <param name="text">The text to estimate tokens for.</param>
    /// <returns>Estimated token count.</returns>
    int EstimateTokens(string text);

    /// <summary>
    /// Estimates the total token count for a collection of messages.
    /// </summary>
    /// <param name="messages">The messages to estimate tokens for.</param>
    /// <returns>Total estimated token count.</returns>
    int EstimateTokens(List<Message> messages);
}

