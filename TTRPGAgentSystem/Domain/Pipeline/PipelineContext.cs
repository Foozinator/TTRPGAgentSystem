using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Data carrier object passed between pipeline stages containing all context needed for message processing.
/// </summary>
public class PipelineContext
{
    /// <summary>
    /// The original incoming message that triggered the pipeline.
    /// </summary>
    public Message OriginalMessage { get; set; } = null!;

    /// <summary>
    /// Character sheet data for the participant processing this message.
    /// </summary>
    public object? CharacterData { get; set; }

    /// <summary>
    /// Recent conversation history from the current scene.
    /// </summary>
    public List<Message> SceneHistory { get; set; } = new();

    /// <summary>
    /// Retrieved memories from past scenes (relevant context).
    /// </summary>
    public List<string> Memories { get; set; } = new();

    /// <summary>
    /// The built prompt for the LLM (after PromptBuildingStage).
    /// </summary>
    public string CurrentPrompt { get; set; } = string.Empty;

    /// <summary>
    /// The raw response from the LLM (after LLMInvocationStage).
    /// </summary>
    public string LLMResponse { get; set; } = string.Empty;

    /// <summary>
    /// Parsed tool calls/requests (e.g., dice roll requests).
    /// </summary>
    public List<object> ToolRequests { get; set; } = new();

    /// <summary>
    /// Final messages to publish (after ResponseParsingStage).
    /// </summary>
    public List<Message> FinalMessages { get; set; } = new();

    /// <summary>
    /// Placeholder message ID (set by MessageReceiptStage) for threading final messages.
    /// </summary>
    public Guid? PlaceholderMessageId { get; set; }

    /// <summary>
    /// Arbitrary stage-specific data storage for passing information between stages.
    /// </summary>
    public Dictionary<string, object> StageData { get; set; } = new();

    /// <summary>
    /// The participant ID of the agent processing this message (set by MessageReceiptStage).
    /// Used for publishing responses with the correct sender ID.
    /// </summary>
    public string? ParticipantId { get; set; }
}

