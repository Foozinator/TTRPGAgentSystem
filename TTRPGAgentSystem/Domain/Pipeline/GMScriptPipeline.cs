using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Pipeline.Stages;

namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Pipeline for processing GM script messages.
/// Reads from script file and publishes narration.
/// </summary>
public class GMScriptPipeline : MessagePipeline
{
    private readonly IChatRoomService _chatRoomService;
    private readonly string _scriptFilePath;
    private readonly string _gmParticipantId;
    private readonly ILoggerFactory _loggerFactory;

    /// <summary>
    /// Initializes a new instance of the GMScriptPipeline class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service.</param>
    /// <param name="scriptFilePath">Path to the GM script file.</param>
    /// <param name="gmParticipantId">The GM participant identifier.</param>
    /// <param name="loggerFactory">Logger factory for creating stage loggers.</param>
    public GMScriptPipeline(
        IChatRoomService chatRoomService,
        string scriptFilePath,
        string gmParticipantId,
        ILoggerFactory loggerFactory)
        : base(loggerFactory.CreateLogger<GMScriptPipeline>(), loggerFactory)
    {
        _chatRoomService = chatRoomService;
        _scriptFilePath = scriptFilePath ?? throw new ArgumentNullException(nameof(scriptFilePath));
        _gmParticipantId = gmParticipantId;
        _loggerFactory = loggerFactory;
        // Initialize stages now that fields are set
        InitializeStages();
    }

    /// <summary>
    /// Initializes the pipeline stages in order.
    /// </summary>
    protected override void InitializeStages()
    {
        // Initialize stages in order
        AddStage(new TriggerDetectionStage(LoggerFactory.CreateLogger<TriggerDetectionStage>()));
        AddStage(new DelayStage(LoggerFactory.CreateLogger<DelayStage>()));
        AddStage(new ScriptRetrievalStage(_scriptFilePath, LoggerFactory.CreateLogger<ScriptRetrievalStage>()));
        AddStage(new GMMessagePublishingStage(_chatRoomService, _gmParticipantId, LoggerFactory.CreateLogger<GMMessagePublishingStage>()));
    }
}

