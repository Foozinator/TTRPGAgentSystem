using Microsoft.Extensions.Logging;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Second stage of GMScriptPipeline: Waits 500ms grace period for additional PC messages.
/// </summary>
public class DelayStage : PipelineStage
{
    private readonly ILogger<DelayStage> _logger;
    private const int DelayMs = 500;

    /// <summary>
    /// Initializes a new instance of the DelayStage class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public DelayStage(ILogger<DelayStage> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "Delay";

    /// <summary>
    /// Executes the stage: waits for grace period to allow additional messages.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result after delay.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        _logger.LogDebug("Waiting {DelayMs}ms grace period", DelayMs);
        await Task.Delay(DelayMs);
        return StageResult.Success();
    }
}

