namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Abstract base class for pipeline stages providing common functionality.
/// </summary>
public abstract class PipelineStage : IPipelineStage
{
    /// <summary>
    /// Gets the name of this stage for logging and debugging.
    /// </summary>
    public abstract string StageName { get; }

    /// <summary>
    /// Gets whether this stage can be retried on failure.
    /// Defaults to false; override in subclasses if retry is supported.
    /// </summary>
    public virtual bool IsRetryable => false;

    /// <summary>
    /// Executes the pipeline stage with the given context.
    /// </summary>
    /// <param name="context">The pipeline context containing all stage data.</param>
    /// <returns>Result indicating success, failure, retry, or skip remaining.</returns>
    public abstract Task<StageResult> ExecuteAsync(PipelineContext context);
}

