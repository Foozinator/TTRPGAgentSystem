using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Services;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Tenth stage of PCAgentPipeline: Calls IGuardrailChecker, on violation publishes violation as threaded message and returns Retry status.
/// </summary>
public class GuardrailValidationStage : PipelineStage
{
    private readonly IGuardrailChecker _guardrailChecker;
    private readonly IChatRoomService _chatRoomService;
    private readonly ILogger<GuardrailValidationStage> _logger;

    /// <summary>
    /// Initializes a new instance of the GuardrailValidationStage class.
    /// </summary>
    /// <param name="guardrailChecker">The guardrail checker service.</param>
    /// <param name="chatRoomService">The chat room service for publishing violation messages.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public GuardrailValidationStage(
        IGuardrailChecker guardrailChecker,
        IChatRoomService chatRoomService,
        ILogger<GuardrailValidationStage> logger)
    {
        _guardrailChecker = guardrailChecker;
        _chatRoomService = chatRoomService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "GuardrailValidation";

    /// <summary>
    /// Gets whether this stage can be retried.
    /// </summary>
    public override bool IsRetryable => true;

    /// <summary>
    /// Executes the stage: validates the response against guardrails.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success if valid, Retry if violations detected.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        var characterId = context.OriginalMessage.SenderId;
        var response = context.LLMResponse;

        var result = await _guardrailChecker.ValidateAsync(response, characterId);

        if (!result.IsValid)
        {
            _logger.LogWarning("Guardrail violations detected for character {CharacterId}: {Violations}",
                characterId, string.Join(", ", result.Violations));

            // Publish violation as threaded message
            if (context.PlaceholderMessageId.HasValue)
            {
                var violationMessage = new SystemMessage(
                    "GuardrailViolation",
                    $"Violations: {string.Join(", ", result.Violations)}\nGuidance: {result.RetryGuidance}",
                    "System")
                {
                    ParentMessageId = context.PlaceholderMessageId.Value
                };

                await _chatRoomService.PublishMessageAsync(violationMessage);
            }

            // Store retry guidance in context
            context.StageData["RetryGuidance"] = result.RetryGuidance;

            // Retry from PromptBuildingStage
            return StageResult.Retry(typeof(PromptBuildingStage));
        }

        return StageResult.Success();
    }
}

