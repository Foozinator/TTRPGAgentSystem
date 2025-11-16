namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Status of a pipeline stage execution.
/// </summary>
public enum StageStatus
{
    /// <summary>
    /// Stage completed successfully, continue to next stage.
    /// </summary>
    Success,

    /// <summary>
    /// Stage failed, stop pipeline execution.
    /// </summary>
    Failure,

    /// <summary>
    /// Stage requests retry from a specific stage (e.g., GuardrailValidationStage).
    /// </summary>
    Retry,

    /// <summary>
    /// Skip remaining stages and proceed to finalization.
    /// </summary>
    SkipRemaining
}

/// <summary>
/// Result of executing a pipeline stage.
/// </summary>
public class StageResult
{
    /// <summary>
    /// The status of the stage execution.
    /// </summary>
    public StageStatus Status { get; set; }

    /// <summary>
    /// Optional error message if status is Failure.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Optional stage type to jump to on Retry status.
    /// </summary>
    public Type? NextStageOverride { get; set; }

    /// <summary>
    /// Creates a successful stage result.
    /// </summary>
    public static StageResult Success() => new() { Status = StageStatus.Success };

    /// <summary>
    /// Creates a failed stage result with an error message.
    /// </summary>
    /// <param name="errorMessage">The error message.</param>
    public static StageResult Failure(string errorMessage) => new()
    {
        Status = StageStatus.Failure,
        ErrorMessage = errorMessage
    };

    /// <summary>
    /// Creates a retry stage result with optional stage override.
    /// </summary>
    /// <param name="nextStageOverride">Optional stage type to retry from.</param>
    public static StageResult Retry(Type? nextStageOverride = null) => new()
    {
        Status = StageStatus.Retry,
        NextStageOverride = nextStageOverride
    };

    /// <summary>
    /// Creates a skip remaining stages result.
    /// </summary>
    public static StageResult SkipRemaining() => new() { Status = StageStatus.SkipRemaining };
}

