using System.Linq;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Simple token estimator using character-based approximation.
/// For MVP, uses a rough approximation: ~4 characters per token.
/// </summary>
public class TokenEstimator : ITokenEstimator
{
    private const double CharactersPerToken = 4.0;

    /// <summary>
    /// Estimates the approximate token count for a given text string.
    /// </summary>
    /// <param name="text">The text to estimate tokens for.</param>
    /// <returns>Estimated token count.</returns>
    public int EstimateTokens(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        // Rough approximation: ~4 characters per token
        // This is a simple heuristic; real tokenizers would be more accurate
        return (int)Math.Ceiling(text.Length / CharactersPerToken);
    }

    /// <summary>
    /// Estimates the total token count for a collection of messages.
    /// </summary>
    /// <param name="messages">The messages to estimate tokens for.</param>
    /// <returns>Total estimated token count.</returns>
    public int EstimateTokens(List<Message> messages)
    {
        if (messages == null || messages.Count == 0)
        {
            return 0;
        }

        return messages.Sum(m => EstimateTokens(m.Content));
    }
}

