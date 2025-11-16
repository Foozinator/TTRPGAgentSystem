using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Abstract base class for message processing pipelines.
/// Manages execution of pipeline stages in order, handling retries and stage results.
/// </summary>
public abstract class MessagePipeline : IMessagePipeline
{
    private readonly List<IPipelineStage> _stages;
    private readonly ILogger<MessagePipeline> _logger;
    private readonly ILoggerFactory? _loggerFactory;

    private bool _stagesInitialized = false;

    /// <summary>
    /// Initializes a new instance of the MessagePipeline class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    /// <param name="loggerFactory">Optional logger factory for creating stage loggers.</param>
    protected MessagePipeline(ILogger<MessagePipeline> logger, ILoggerFactory? loggerFactory = null)
    {
        _logger = logger;
        _loggerFactory = loggerFactory;
        _stages = new List<IPipelineStage>();
        // Don't initialize stages here - let derived classes do it after their constructors complete
    }

    /// <summary>
    /// Ensures stages are initialized. Called automatically before processing messages.
    /// </summary>
    private void EnsureStagesInitialized()
    {
        if (!_stagesInitialized)
        {
            InitializeStages();
            _stagesInitialized = true;
        }
    }

    /// <summary>
    /// Gets the logger factory for creating stage-specific loggers.
    /// </summary>
    protected ILoggerFactory LoggerFactory => _loggerFactory ?? throw new InvalidOperationException("LoggerFactory is required but was not provided. Pass ILoggerFactory to the base constructor.");

    /// <summary>
    /// Initializes the pipeline stages. Must be implemented by subclasses to add their specific stages.
    /// </summary>
    protected abstract void InitializeStages();

    /// <summary>
    /// Adds a stage to the pipeline.
    /// </summary>
    /// <param name="stage">The stage to add.</param>
    protected void AddStage(IPipelineStage stage)
    {
        _stages.Add(stage);
    }

    /// <summary>
    /// Processes a message through the pipeline stages.
    /// </summary>
    /// <param name="message">The message to process.</param>
    /// <param name="participantId">Optional participant ID of the agent processing this message. Used for setting correct SenderId in responses.</param>
    /// <returns>Task representing the async operation.</returns>
    public virtual async Task ProcessMessageAsync(Message message, string? participantId = null)
    {
        EnsureStagesInitialized();

        var context = new PipelineContext
        {
            OriginalMessage = message,
            ParticipantId = participantId
        };

        int currentStageIndex = 0;

        while (currentStageIndex < _stages.Count)
        {
            var stage = _stages[currentStageIndex];
            _logger.LogDebug("Executing stage {StageName} for message {MessageId}", stage.StageName, message.Id);

            try
            {
                var result = await stage.ExecuteAsync(context);

                switch (result.Status)
                {
                    case StageStatus.Success:
                        currentStageIndex++;
                        break;

                    case StageStatus.Failure:
                        _logger.LogError("Stage {StageName} failed: {ErrorMessage}", stage.StageName, result.ErrorMessage);
                        return; // Stop pipeline execution

                    case StageStatus.Retry:
                        _logger.LogInformation("Stage {StageName} requested retry", stage.StageName);
                        if (result.NextStageOverride != null)
                        {
                            // Find the stage to retry from
                            var retryStageIndex = _stages.FindIndex(s => s.GetType() == result.NextStageOverride);
                            if (retryStageIndex >= 0)
                            {
                                currentStageIndex = retryStageIndex;
                            }
                            else
                            {
                                _logger.LogWarning("Could not find stage type {StageType} for retry", result.NextStageOverride.Name);
                                currentStageIndex++;
                            }
                        }
                        else
                        {
                            // Retry from current stage
                            // (no change to currentStageIndex)
                        }
                        break;

                    case StageStatus.SkipRemaining:
                        _logger.LogDebug("Stage {StageName} requested skip remaining stages", stage.StageName);
                        return; // Exit pipeline
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in stage {StageName}", stage.StageName);
                return; // Stop pipeline execution on exception
            }
        }

        _logger.LogDebug("Pipeline completed for message {MessageId}", message.Id);
    }
}

