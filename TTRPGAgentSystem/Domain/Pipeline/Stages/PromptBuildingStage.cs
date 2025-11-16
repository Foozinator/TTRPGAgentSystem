using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Services;
using TTRPGAgentSystem.Infrastructure.Templates;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Fifth stage of PCAgentPipeline: Uses IPromptTemplate to combine character sheet + guardrails + scene history + current message.
/// </summary>
public class PromptBuildingStage : PipelineStage
{
    private readonly IPromptTemplate _promptTemplate;
    private readonly ICharacterRepository _characterRepository;
    private readonly ILogger<PromptBuildingStage> _logger;

    /// <summary>
    /// Initializes a new instance of the PromptBuildingStage class.
    /// </summary>
    /// <param name="promptTemplate">The prompt template service.</param>
    /// <param name="characterRepository">The character repository for loading character data.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public PromptBuildingStage(
        IPromptTemplate promptTemplate,
        ICharacterRepository characterRepository,
        ILogger<PromptBuildingStage> logger)
    {
        _promptTemplate = promptTemplate;
        _characterRepository = characterRepository;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "PromptBuilding";

    /// <summary>
    /// Executes the stage: builds the prompt for the LLM.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        // Load character sheet
        var characterId = context.ParticipantId;
        var characterSheet = await _characterRepository.LoadCharacterAsync(characterId);
        context.CharacterData = characterSheet;

        // Build guardrails list (can be enhanced later)
        var guardrails = new List<string>
        {
            "Stay in character at all times",
            "Do not narrate actions of other characters or NPCs",
            "Respond only with your character's thoughts, speech, and actions"
        };

        // Build the prompt
        var systemPrompt = _promptTemplate.BuildSystemPrompt(characterSheet, guardrails);
        var userPrompt = _promptTemplate.BuildUserPrompt(
            context.SceneHistory,
            context.OriginalMessage,
            context.Memories.Count > 0 ? context.Memories : null);

        context.CurrentPrompt = $"{systemPrompt}\n\n{userPrompt}";

        _logger.LogDebug("Built prompt for character {CharacterId} ({PromptLength} chars)", 
            characterId, context.CurrentPrompt.Length);

        return StageResult.Success();
    }
}

