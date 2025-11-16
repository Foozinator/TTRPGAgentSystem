using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Seventh stage of PCAgentPipeline: Extracts character speech/actions and identifies tool calls (dice rolls).
/// </summary>
public class ResponseParsingStage : PipelineStage
{
    private readonly ILogger<ResponseParsingStage> _logger;

    /// <summary>
    /// Initializes a new instance of the ResponseParsingStage class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public ResponseParsingStage(ILogger<ResponseParsingStage> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "ResponseParsing";

    /// <summary>
    /// Executes the stage: parses the LLM response to extract speech, actions, and tool calls.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        var response = context.LLMResponse;
        var senderId = context.OriginalMessage.SenderId;

        // Simple parsing: look for common patterns
        // TODO: Enhance with more sophisticated parsing or structured output from LLM
        
        // Check for dice roll notation (e.g., "roll 1d20+4" or "1d20+4")
        var diceRollPattern = System.Text.RegularExpressions.Regex.Match(
            response, 
            @"(\d+d\d+(?:\+\d+)?(?:-\d+)?)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        if (diceRollPattern.Success)
        {
            var diceNotation = diceRollPattern.Groups[1].Value;
            context.ToolRequests.Add(new { Type = "DiceRoll", Notation = diceNotation });
            _logger.LogDebug("Detected dice roll request: {DiceNotation}", diceNotation);
        }

        // Extract speech (text in quotes or after "says:")
        var speechPattern = System.Text.RegularExpressions.Regex.Match(
            response,
            @"(?:says?|speaks?):\s*[""']([^""']+)[""']|[""']([^""']+)[""']",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        string? speech = null;
        if (speechPattern.Success)
        {
            speech = speechPattern.Groups[1].Success ? speechPattern.Groups[1].Value : speechPattern.Groups[2].Value;
        }
        else
        {
            // If no quotes, take first sentence as speech
            var firstSentence = response.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(firstSentence))
            {
                speech = firstSentence.Trim();
            }
        }

        // Extract actions (text describing actions, often starts with "I" or character name)
        string? action = null;
        var actionPattern = System.Text.RegularExpressions.Regex.Match(
            response,
            @"(?:I|The character)\s+([^.!?]+(?:draws?|moves?|attacks?|casts?|uses?|takes?|picks?)[^.!?]*)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        if (actionPattern.Success)
        {
            action = actionPattern.Groups[1].Value.Trim();
        }

        // Store parsed content
        if (!string.IsNullOrWhiteSpace(speech))
        {
            context.StageData["Speech"] = speech;
        }

        if (!string.IsNullOrWhiteSpace(action))
        {
            context.StageData["Action"] = action;
        }

        // If no speech or action extracted, use the raw response as speech
        if (string.IsNullOrWhiteSpace(speech) && string.IsNullOrWhiteSpace(action))
        {
            context.StageData["Speech"] = response.Trim();
        }

        _logger.LogDebug("Parsed response: Speech={HasSpeech}, Action={HasAction}, ToolRequests={ToolCount}",
            !string.IsNullOrWhiteSpace(speech), !string.IsNullOrWhiteSpace(action), context.ToolRequests.Count);

        return Task.FromResult(StageResult.Success());
    }
}

