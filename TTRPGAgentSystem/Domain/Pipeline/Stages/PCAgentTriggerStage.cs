using Microsoft.Extensions.Logging;
using System;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// First stage of PCAgentPipeline: filters incoming messages so the PC agent only
/// reacts to finalized Speech messages from GM or Human, and ignores placeholders and system events.
/// </summary>
public class PCAgentTriggerStage : PipelineStage
{
	private readonly ILogger<PCAgentTriggerStage> _logger;

	/// <summary>
	/// Initializes a new instance of the <see cref="PCAgentTriggerStage"/> class.
	/// </summary>
	/// <param name="logger">Logger instance for diagnostic output.</param>
	public PCAgentTriggerStage(ILogger<PCAgentTriggerStage> logger)
	{
		_logger = logger;
	}

	/// <summary>
	/// Gets the name of this stage.
	/// </summary>
	public override string StageName => "PCAgentTrigger";

	/// <summary>
	/// Executes the stage: allows only Speech messages from GM or Human and skips others.
	/// </summary>
	/// <param name="context">The pipeline context.</param>
	/// <returns>Success if message should be processed, SkipRemaining otherwise.</returns>
	public override Task<StageResult> ExecuteAsync(PipelineContext context)
	{
		var message = context.OriginalMessage;

		// Skip placeholders
		if (message.Type == MessageType.Placeholder)
		{
			_logger.LogDebug("PC trigger: skipping placeholder message");
			return Task.FromResult(StageResult.SkipRemaining());
		}

		// Skip system messages (scene transitions, etc.)
		if (message.Type == MessageType.System)
		{
			_logger.LogDebug("PC trigger: skipping system message {MessageId}", message.Id);
			return Task.FromResult(StageResult.SkipRemaining());
		}

		// Only process speech
		if (message.Type != MessageType.Speech)
		{
			_logger.LogDebug("PC trigger: skipping non-speech message {MessageId} of type {MessageType}", message.Id, message.Type);
			return Task.FromResult(StageResult.SkipRemaining());
		}

		// Only respond to GM or Human messages
		if (!string.Equals(message.SenderId, "GM", StringComparison.OrdinalIgnoreCase) &&
			!string.Equals(message.SenderId, "Human", StringComparison.OrdinalIgnoreCase))
		{
			_logger.LogDebug("PC trigger: skipping speech from {SenderId}", message.SenderId);
			return Task.FromResult(StageResult.SkipRemaining());
		}

		_logger.LogDebug("PC trigger: accepted speech {MessageId} from {SenderId}", message.Id, message.SenderId);
		return Task.FromResult(StageResult.Success());
	}
}


