namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Interface for pipeline stages that process messages.
/// </summary>
public interface IPipelineStage
{
    /// <summary>
    /// Gets the name of this stage for logging and debugging.
    /// </summary>
    string StageName { get; }

    /// <summary>
    /// Gets whether this stage can be retried on failure.
    /// </summary>
    bool IsRetryable { get; }

    /// <summary>
    /// Executes the pipeline stage with the given context.
    /// </summary>
    /// <param name="context">The pipeline context containing all stage data.</param>
    /// <returns>Result indicating success, failure, retry, or skip remaining.</returns>
    Task<StageResult> ExecuteAsync(PipelineContext context);
}

