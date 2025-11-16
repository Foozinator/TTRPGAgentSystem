using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Pipeline.Stages;
using TTRPGAgentSystem.Domain.Services;
using TTRPGAgentSystem.Domain.Storage;
using TTRPGAgentSystem.Infrastructure.LLM;
using TTRPGAgentSystem.Infrastructure.Templates;

namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Pipeline for processing PC agent messages through the full AI agent workflow.
/// </summary>
public class PCAgentPipeline : MessagePipeline
{
    private readonly IChatRoomService _chatRoomService;
    private readonly IMessageStore _messageStore;
    private readonly ITokenEstimator _tokenEstimator;
    private readonly IMemoryService _memoryService;
    private readonly ICharacterRepository _characterRepository;
    private readonly IPromptTemplate _promptTemplate;
    private readonly IAnthropicClient _anthropicClient;
    private readonly IGuardrailChecker _guardrailChecker;
    private readonly ILoggerFactory _loggerFactory;

    /// <summary>
    /// Initializes a new instance of the PCAgentPipeline class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service.</param>
    /// <param name="messageStore">The message store.</param>
    /// <param name="tokenEstimator">The token estimator.</param>
    /// <param name="memoryService">The memory service.</param>
    /// <param name="characterRepository">The character repository.</param>
    /// <param name="promptTemplate">The prompt template.</param>
    /// <param name="anthropicClient">The Anthropic client.</param>
    /// <param name="guardrailChecker">The guardrail checker.</param>
    /// <param name="loggerFactory">Logger factory for creating stage loggers.</param>
    public PCAgentPipeline(
        IChatRoomService chatRoomService,
        IMessageStore messageStore,
        ITokenEstimator tokenEstimator,
        IMemoryService memoryService,
        ICharacterRepository characterRepository,
        IPromptTemplate promptTemplate,
        IAnthropicClient anthropicClient,
        IGuardrailChecker guardrailChecker,
        ILoggerFactory loggerFactory)
        : base(loggerFactory.CreateLogger<PCAgentPipeline>(), loggerFactory)
    {
        _chatRoomService = chatRoomService;
        _messageStore = messageStore;
        _tokenEstimator = tokenEstimator;
        _memoryService = memoryService;
        _characterRepository = characterRepository;
        _promptTemplate = promptTemplate;
        _anthropicClient = anthropicClient;
        _guardrailChecker = guardrailChecker;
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
        AddStage(new PCAgentTriggerStage(LoggerFactory.CreateLogger<PCAgentTriggerStage>()));
        AddStage(new MessageReceiptStage(_chatRoomService, LoggerFactory.CreateLogger<MessageReceiptStage>()));
        AddStage(new ContextAssemblyStage(_messageStore, _tokenEstimator, LoggerFactory.CreateLogger<ContextAssemblyStage>()));
        AddStage(new MemoryRetrievalStage(_memoryService, _tokenEstimator, LoggerFactory.CreateLogger<MemoryRetrievalStage>()));
        AddStage(new CompressionCheckStage(_memoryService, _tokenEstimator, LoggerFactory.CreateLogger<CompressionCheckStage>()));
        AddStage(new PromptBuildingStage(_promptTemplate, _characterRepository, LoggerFactory.CreateLogger<PromptBuildingStage>()));
        AddStage(new LLMInvocationStage(_anthropicClient, LoggerFactory.CreateLogger<LLMInvocationStage>()));
        AddStage(new ResponseParsingStage(LoggerFactory.CreateLogger<ResponseParsingStage>()));
        AddStage(new ToolCoordinationStage(_chatRoomService, LoggerFactory.CreateLogger<ToolCoordinationStage>()));
        AddStage(new ToolWaitStage(_messageStore, LoggerFactory.CreateLogger<ToolWaitStage>()));
        AddStage(new GuardrailValidationStage(_guardrailChecker, _chatRoomService, LoggerFactory.CreateLogger<GuardrailValidationStage>()));
        AddStage(new MessagePublishingStage(_chatRoomService, LoggerFactory.CreateLogger<MessagePublishingStage>()));
    }
}

