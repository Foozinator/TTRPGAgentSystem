using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Interface for message processing pipelines.
/// </summary>
public interface IMessagePipeline
{
    /// <summary>
    /// Processes a message through the pipeline stages.
    /// </summary>
    /// <param name="message">The message to process.</param>
    /// <param name="participantId">Optional participant ID of the agent processing this message. Used for setting correct SenderId in responses.</param>
    /// <returns>Task representing the async operation.</returns>
    Task ProcessMessageAsync(Message message, string? participantId = null);
}

