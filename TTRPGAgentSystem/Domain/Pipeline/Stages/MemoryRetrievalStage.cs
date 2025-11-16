using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Services;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Third stage of PCAgentPipeline: Calls IMemoryService to retrieve relevant memories if space allows.
/// </summary>
public class MemoryRetrievalStage : PipelineStage
{
    private readonly IMemoryService _memoryService;
    private readonly ITokenEstimator _tokenEstimator;
    private readonly ILogger<MemoryRetrievalStage> _logger;
    private const int MaxMemoryTokens = 500; // Maximum tokens to allocate for memories

    /// <summary>
    /// Initializes a new instance of the MemoryRetrievalStage class.
    /// </summary>
    /// <param name="memoryService">The memory service for retrieving past context.</param>
    /// <param name="tokenEstimator">The token estimator for calculating token counts.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public MemoryRetrievalStage(
        IMemoryService memoryService,
        ITokenEstimator tokenEstimator,
        ILogger<MemoryRetrievalStage> logger)
    {
        _memoryService = memoryService;
        _tokenEstimator = tokenEstimator;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "MemoryRetrieval";

    /// <summary>
    /// Executes the stage: retrieves relevant memories if token budget allows.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result.</returns>
    public override async Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        var currentTokenCount = (int)(context.StageData.GetValueOrDefault("TokenCount") ?? 0);

        // Only retrieve memories if we have space
        if (currentTokenCount < MaxMemoryTokens)
        {
            // Build query from current message content
            var query = context.OriginalMessage.Content;
            var memories = await _memoryService.RetrieveRelevantMemoriesAsync(query);
            
            var memoryTokens = _tokenEstimator.EstimateTokens(string.Join("\n", memories));
            
            // Only use memories if they fit in budget
            if (memoryTokens <= MaxMemoryTokens - currentTokenCount)
            {
                context.Memories = memories;
                _logger.LogDebug("Retrieved {MemoryCount} memories ({MemoryTokens} tokens)", 
                    memories.Count, memoryTokens);
            }
            else
            {
                _logger.LogDebug("Skipping memory retrieval: would exceed token budget");
            }
        }
        else
        {
            _logger.LogDebug("Skipping memory retrieval: token budget already full");
        }

        return StageResult.Success();
    }
}

