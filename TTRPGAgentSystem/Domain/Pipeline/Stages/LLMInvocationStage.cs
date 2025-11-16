using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Infrastructure.LLM;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Sixth stage of PCAgentPipeline: Calls IAnthropicClient and captures response.
/// </summary>
public class LLMInvocationStage : PipelineStage
{
    private readonly IAnthropicClient _anthropicClient;
    private readonly ILogger<LLMInvocationStage> _logger;

    /// <summary>
    /// Initializes a new instance of the LLMInvocationStage class.
    /// </summary>
    /// <param name="anthropicClient">The Anthropic API client.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public LLMInvocationStage(IAnthropicClient anthropicClient, ILogger<LLMInvocationStage> logger)
    {
        _anthropicClient = anthropicClient;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "LLMInvocation";

    /// <summary>
    /// Executes the stage: invokes the LLM with the built prompt.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result, or Failure if LLM call fails.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        try
        {
            _logger.LogDebug("Invoking LLM with prompt length {PromptLength}", context.CurrentPrompt.Length);
            
            var response = await _anthropicClient.SendPromptAsync(context.CurrentPrompt);
            context.LLMResponse = response;

            _logger.LogDebug("Received LLM response length {ResponseLength}", response.Length);
            return StageResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LLM invocation failed");
            return StageResult.Failure($"LLM invocation failed: {ex.Message}");
        }
    }
}

