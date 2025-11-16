using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// First stage of GMScriptPipeline: Verifies incoming message is finalized (not placeholder) from PC.
/// </summary>
public class TriggerDetectionStage : PipelineStage
{
    private readonly ILogger<TriggerDetectionStage> _logger;

    /// <summary>
    /// Initializes a new instance of the TriggerDetectionStage class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public TriggerDetectionStage(ILogger<TriggerDetectionStage> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "TriggerDetection";

    /// <summary>
    /// Executes the stage: verifies the message is a finalized PC agent Speech message (not placeholder, system, or GM).
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success if message is valid, SkipRemaining if not.</returns>
    public override Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        var message = context.OriginalMessage;

        // Skip placeholders
        if (message.Type == MessageType.Placeholder)
        {
            _logger.LogDebug("Skipping placeholder message");
            return Task.FromResult(StageResult.SkipRemaining());
        }

        // Skip system messages (scene transitions, etc.)
        if (message.Type == MessageType.System)
        {
            _logger.LogDebug("Skipping system message {MessageId} (GM script should not respond to scene changes)", message.Id);
            return Task.FromResult(StageResult.SkipRemaining());
        }

        // Only process Speech messages from PC agents (not GM or system)
        // PC agents are identified by SenderId starting with "PC" (e.g., "PC1", "PC2")
        if (message.Type != MessageType.Speech)
        {
            _logger.LogDebug("Skipping non-speech message {MessageId} of type {MessageType}", message.Id, message.Type);
            return Task.FromResult(StageResult.SkipRemaining());
        }

        // Check if sender is a PC agent (starts with "PC")
        if (!message.SenderId.StartsWith("PC", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogDebug("Skipping message {MessageId} from {SenderId} (not a PC agent)", message.Id, message.SenderId);
            return Task.FromResult(StageResult.SkipRemaining());
        }

        _logger.LogDebug("Trigger detected: Speech message {MessageId} from PC agent {SenderId}", message.Id, message.SenderId);
        return Task.FromResult(StageResult.Success());
    }
}

