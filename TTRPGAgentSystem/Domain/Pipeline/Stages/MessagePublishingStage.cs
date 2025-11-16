using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Eleventh stage of PCAgentPipeline: Creates final Message objects and publishes via ChatRoomService with ParentMessageId set.
/// </summary>
public class MessagePublishingStage : PipelineStage
{
    private readonly IChatRoomService _chatRoomService;
    private readonly ILogger<MessagePublishingStage> _logger;

    /// <summary>
    /// Initializes a new instance of the MessagePublishingStage class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service for publishing messages.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public MessagePublishingStage(IChatRoomService chatRoomService, ILogger<MessagePublishingStage> logger)
    {
        _chatRoomService = chatRoomService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "MessagePublishing";

    /// <summary>
    /// Executes the stage: creates and publishes final messages.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        // Use ParticipantId if set (the agent processing the message), otherwise fall back to OriginalMessage.SenderId
        // This ensures PC agents publish with their own ID (e.g., "PC1") not the ID of who sent them the message
        var senderId = context.ParticipantId ?? context.OriginalMessage.SenderId;
        var parentId = context.PlaceholderMessageId;

        // Create speech message if available
        if (context.StageData.TryGetValue("Speech", out var speechObj) && speechObj is string speech && !string.IsNullOrWhiteSpace(speech))
        {
            var speechMessage = new SpeechMessage(speech, senderId)
            {
                ParentMessageId = parentId
            };
            await _chatRoomService.PublishMessageAsync(speechMessage);
            _logger.LogDebug("Published speech message: {Content}", speech);
        }

        // Create action message if available
        if (context.StageData.TryGetValue("Action", out var actionObj) && actionObj is string action && !string.IsNullOrWhiteSpace(action))
        {
            var actionMessage = new ActionMessage(action, senderId)
            {
                ParentMessageId = parentId
            };
            await _chatRoomService.PublishMessageAsync(actionMessage);
            _logger.LogDebug("Published action message: {Content}", action);
        }

        // If no speech or action was published, publish the raw response as speech
        if (!context.StageData.ContainsKey("Speech") && !context.StageData.ContainsKey("Action"))
        {
            var fallbackMessage = new SpeechMessage(context.LLMResponse.Trim(), senderId)
            {
                ParentMessageId = parentId
            };
            await _chatRoomService.PublishMessageAsync(fallbackMessage);
            _logger.LogDebug("Published fallback speech message");
        }

        return StageResult.Success();
    }
}

