using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Services;
using TTRPGAgentSystem.Domain.Storage;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Second stage of PCAgentPipeline: Queries MessageStore for scene history and calculates token count.
/// </summary>
public class ContextAssemblyStage : PipelineStage
{
    private readonly IMessageStore _messageStore;
    private readonly ITokenEstimator _tokenEstimator;
    private readonly ILogger<ContextAssemblyStage> _logger;

    /// <summary>
    /// Initializes a new instance of the ContextAssemblyStage class.
    /// </summary>
    /// <param name="messageStore">The message store for querying history.</param>
    /// <param name="tokenEstimator">The token estimator for calculating token counts.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public ContextAssemblyStage(
        IMessageStore messageStore,
        ITokenEstimator tokenEstimator,
        ILogger<ContextAssemblyStage> logger)
    {
        _messageStore = messageStore;
        _tokenEstimator = tokenEstimator;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "ContextAssembly";

    /// <summary>
    /// Executes the stage: queries recent message history and calculates token count.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        // Query recent scene history (last 50 messages, excluding placeholders)
        var query = new HistoryQuery
        {
            MaxResults = 50,
            ExcludePlaceholders = true,
            StartTime = DateTime.UtcNow.AddHours(-1) // Last hour of messages
        };

        var history = await _messageStore.QueryAsync(query);
        context.SceneHistory = history;

        // Calculate token count
        var tokenCount = _tokenEstimator.EstimateTokens(history);
        context.StageData["TokenCount"] = tokenCount;

        _logger.LogDebug("Assembled context: {MessageCount} messages, {TokenCount} tokens", 
            history.Count, tokenCount);

        return StageResult.Success();
    }
}

