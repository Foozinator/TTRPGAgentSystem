using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Storage;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Ninth stage of PCAgentPipeline: Blocks until DiceRollResultMessage received or timeout.
/// </summary>
public class ToolWaitStage : PipelineStage
{
    private readonly IMessageStore _messageStore;
    private readonly ILogger<ToolWaitStage> _logger;
    private const int TimeoutSeconds = 10;
    private const int PollIntervalMs = 100;

    /// <summary>
    /// Initializes a new instance of the ToolWaitStage class.
    /// </summary>
    /// <param name="messageStore">The message store for checking for results.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public ToolWaitStage(IMessageStore messageStore, ILogger<ToolWaitStage> logger)
    {
        _messageStore = messageStore;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "ToolWait";

    /// <summary>
    /// Executes the stage: waits for tool results (dice rolls) or times out.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result (continues even if timeout).</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        // Check if we're waiting for a dice roll
        if (!context.StageData.ContainsKey("DiceRollRequestId"))
        {
            return StageResult.Success(); // No tool requests, skip waiting
        }

        var requestId = (Guid)context.StageData["DiceRollRequestId"]!;
        var startTime = DateTime.UtcNow;

        _logger.LogDebug("Waiting for dice roll result for request {RequestId}", requestId);

        while ((DateTime.UtcNow - startTime).TotalSeconds < TimeoutSeconds)
        {
            // Query for dice roll results matching this request
            var query = new Domain.Storage.HistoryQuery
            {
                MessageType = MessageType.DiceRollResult,
                StartTime = startTime
            };

            var results = await _messageStore.QueryAsync(query);
            var matchingResult = results.OfType<DiceRollResultMessage>()
                .FirstOrDefault(r => r.RequestMessageId == requestId);

            if (matchingResult != null)
            {
                context.StageData["DiceRollResult"] = matchingResult;
                _logger.LogDebug("Received dice roll result: {Result}", matchingResult.Content);
                return StageResult.Success();
            }

            await Task.Delay(PollIntervalMs);
        }

        _logger.LogWarning("Timeout waiting for dice roll result for request {RequestId}", requestId);
        return StageResult.Success(); // Continue anyway, tool result may come later
    }
}

