namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Result of guardrail validation.
/// </summary>
public class GuardrailResult
{
    /// <summary>
    /// Whether the response passed validation.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// List of violation descriptions if validation failed.
    /// </summary>
    public List<string> Violations { get; set; } = new();

    /// <summary>
    /// Guidance text to include in retry prompt when violations are detected.
    /// </summary>
    public string RetryGuidance { get; set; } = string.Empty;
}

/// <summary>
/// Interface for validating agent responses against guardrails.
/// Guardrails ensure agents stay in character and follow game rules.
/// </summary>
public interface IGuardrailChecker
{
    /// <summary>
    /// Validates an agent response against guardrails for a specific character.
    /// </summary>
    /// <param name="agentResponse">The agent's response text.</param>
    /// <param name="characterId">The character ID to check guardrails for.</param>
    /// <returns>Validation result with violations if any.</returns>
    Task<GuardrailResult> ValidateAsync(string agentResponse, string characterId);
}

