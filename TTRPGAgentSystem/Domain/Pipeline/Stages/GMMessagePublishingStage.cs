using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Fourth stage of GMScriptPipeline: Creates NarrationMessage (SystemMessage) and publishes via ChatRoomService.
/// </summary>
public class GMMessagePublishingStage : PipelineStage
{
    private readonly IChatRoomService _chatRoomService;
    private readonly ILogger<GMMessagePublishingStage> _logger;
    private readonly string _gmParticipantId;

    /// <summary>
    /// Initializes a new instance of the GMMessagePublishingStage class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service for publishing messages.</param>
    /// <param name="gmParticipantId">The GM participant identifier.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public GMMessagePublishingStage(
        IChatRoomService chatRoomService,
        string gmParticipantId,
        ILogger<GMMessagePublishingStage> logger)
    {
        _chatRoomService = chatRoomService;
        _gmParticipantId = gmParticipantId;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "GMMessagePublishing";

    /// <summary>
    /// Executes the stage: publishes the GM narration message.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        if (!context.StageData.TryGetValue("ScriptContent", out var scriptContentObj) || 
            scriptContentObj is not string scriptContent)
        {
            _logger.LogWarning("No script content found in context");
            return StageResult.SkipRemaining();
        }

        // Determine message type based on content
        // If it starts with "Scene:", it's a system message
        Message message;
        if (scriptContent.StartsWith("Scene:", StringComparison.OrdinalIgnoreCase))
        {
            message = new SystemMessage("SceneTransition", scriptContent, _gmParticipantId);
        }
        else
        {
            // Otherwise, treat as GM narration (speech)
            message = new SpeechMessage(scriptContent, _gmParticipantId);
        }

        await _chatRoomService.PublishMessageAsync(message);
        _logger.LogDebug("Published GM message: {Content}", scriptContent);

        return StageResult.Success();
    }
}

