using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// First stage of PCAgentPipeline: Posts a PlaceholderMessage immediately to indicate processing has started.
/// </summary>
public class MessageReceiptStage : PipelineStage
{
    private readonly IChatRoomService _chatRoomService;
    private readonly ILogger<MessageReceiptStage> _logger;

    /// <summary>
    /// Initializes a new instance of the MessageReceiptStage class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service for publishing messages.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public MessageReceiptStage(IChatRoomService chatRoomService, ILogger<MessageReceiptStage> logger)
    {
        _chatRoomService = chatRoomService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "MessageReceipt";

    /// <summary>
    /// Executes the stage: posts a placeholder message to indicate processing has started.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        // Use ParticipantId from context (set by pipeline) - this is the agent processing the message
        // Fall back to OriginalMessage.SenderId only if ParticipantId is not set (shouldn't happen for PC agents)
        var participantId = context.ParticipantId ?? context.OriginalMessage.SenderId;
        
        var placeholder = new PlaceholderMessage("thinking...", participantId);
        await _chatRoomService.PublishMessageAsync(placeholder);
        context.PlaceholderMessageId = placeholder.Id;
        // Ensure ParticipantId is set in context for later stages
        if (context.ParticipantId == null)
        {
            context.ParticipantId = participantId;
        }
        _logger.LogDebug("Posted placeholder message {PlaceholderId} for original message {MessageId} from participant {ParticipantId}", 
            placeholder.Id, context.OriginalMessage.Id, participantId);
        return StageResult.Success();
    }
}

