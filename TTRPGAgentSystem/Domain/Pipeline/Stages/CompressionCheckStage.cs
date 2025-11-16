using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Services;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Fourth stage of PCAgentPipeline: If token threshold met, compresses context and replaces scene history with summary.
/// </summary>
public class CompressionCheckStage : PipelineStage
{
    private readonly IMemoryService _memoryService;
    private readonly ITokenEstimator _tokenEstimator;
    private readonly ILogger<CompressionCheckStage> _logger;
    private const int CompressionThreshold = 3000; // Token threshold for compression

    /// <summary>
    /// Initializes a new instance of the CompressionCheckStage class.
    /// </summary>
    /// <param name="memoryService">The memory service for compressing context.</param>
    /// <param name="tokenEstimator">The token estimator for calculating token counts.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public CompressionCheckStage(
        IMemoryService memoryService,
        ITokenEstimator tokenEstimator,
        ILogger<CompressionCheckStage> logger)
    {
        _memoryService = memoryService;
        _tokenEstimator = tokenEstimator;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "CompressionCheck";

    /// <summary>
    /// Executes the stage: compresses context if token threshold is exceeded.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        var currentTokenCount = (int)(context.StageData.GetValueOrDefault("TokenCount") ?? 0);

        if (currentTokenCount > CompressionThreshold)
        {
            _logger.LogInformation("Token count {TokenCount} exceeds threshold {Threshold}, compressing context", 
                currentTokenCount, CompressionThreshold);

            // Compress the scene history
            var compressed = await _memoryService.CompressContextAsync(context.SceneHistory);
            
            // Replace scene history with compressed summary (as a single system message for context)
            // Note: In a real implementation, this would be more sophisticated
            context.SceneHistory.Clear();
            context.StageData["CompressedContext"] = compressed;
            context.StageData["TokenCount"] = _tokenEstimator.EstimateTokens(compressed);

            _logger.LogDebug("Compressed context from {OldTokens} to {NewTokens} tokens", 
                currentTokenCount, context.StageData["TokenCount"]);
        }

        return StageResult.Success();
    }
}

