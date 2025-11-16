using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Eighth stage of PCAgentPipeline: If dice roll needed, publishes DiceRollRequestMessage via ChatRoomService.
/// </summary>
public class ToolCoordinationStage : PipelineStage
{
    private readonly IChatRoomService _chatRoomService;
    private readonly ILogger<ToolCoordinationStage> _logger;

    /// <summary>
    /// Initializes a new instance of the ToolCoordinationStage class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service for publishing messages.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public ToolCoordinationStage(IChatRoomService chatRoomService, ILogger<ToolCoordinationStage> logger)
    {
        _chatRoomService = chatRoomService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "ToolCoordination";

    /// <summary>
    /// Executes the stage: publishes tool requests (e.g., dice rolls) to the chat room.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        foreach (var toolRequest in context.ToolRequests)
        {
            // Handle dice roll requests
            if (toolRequest is { } request && request.GetType().GetProperty("Type")?.GetValue(request)?.ToString() == "DiceRoll")
            {
                var notation = request.GetType().GetProperty("Notation")?.GetValue(request)?.ToString();
                if (!string.IsNullOrEmpty(notation))
                {
                    var diceRequest = new DiceRollRequestMessage(notation, context.OriginalMessage.SenderId);
                    await _chatRoomService.PublishMessageAsync(diceRequest);
                    context.StageData["DiceRollRequestId"] = diceRequest.Id;
                    _logger.LogDebug("Published dice roll request: {DiceNotation}", notation);
                }
            }
        }

        return StageResult.Success();
    }
}

