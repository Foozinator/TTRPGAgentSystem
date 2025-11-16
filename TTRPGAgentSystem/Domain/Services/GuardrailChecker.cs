using Microsoft.Extensions.Logging;

namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Basic guardrail checker implementation for MVP.
/// For MVP, always returns valid (no enforcement yet, but structure in place).
/// Can be enhanced later with regex/keyword matching or LLM-based validation.
/// </summary>
public class GuardrailChecker : IGuardrailChecker
{
    private readonly ILogger<GuardrailChecker> _logger;

    /// <summary>
    /// Initializes a new instance of the GuardrailChecker class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public GuardrailChecker(ILogger<GuardrailChecker> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Validates an agent response against guardrails for a specific character.
    /// </summary>
    /// <param name="agentResponse">The agent's response text.</param>
    /// <param name="characterId">The character ID to check guardrails for.</param>
    /// <returns>Validation result with violations if any.</returns>
    public Task<GuardrailResult> ValidateAsync(string agentResponse, string characterId)
    {
        // MVP: Always return valid
        // TODO: Implement actual guardrail checking (e.g., check for NPC narration, out-of-character behavior)
        _logger.LogDebug("Validating response for character {CharacterId}", characterId);

        var result = new GuardrailResult
        {
            IsValid = true,
            Violations = new List<string>(),
            RetryGuidance = string.Empty
        };

        return Task.FromResult(result);
    }
}

