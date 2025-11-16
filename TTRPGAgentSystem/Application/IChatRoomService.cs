using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Storage;

namespace TTRPGAgentSystem.Application;

/// <summary>
/// Interface for the central chat room service acting as an event bus.
/// Routes messages to subscribers based on filters and manages message history.
/// </summary>
public interface IChatRoomService
{
    /// <summary>
    /// Publishes a message to the chat room, routing it to all matching subscribers.
    /// </summary>
    /// <param name="message">The message to publish.</param>
    Task PublishMessageAsync(Message message);

    /// <summary>
    /// Retrieves message history based on query parameters.
    /// </summary>
    /// <param name="query">The history query parameters.</param>
    /// <returns>List of messages matching the query.</returns>
    Task<IEnumerable<Message>> GetHistoryAsync(HistoryQuery query);

    /// <summary>
    /// Subscribes a participant to receive messages.
    /// </summary>
    /// <param name="participantId">The participant identifier.</param>
    /// <param name="filter">Optional filter for message types/senders. Null means subscribe to all.</param>
    /// <param name="handler">The message handler function.</param>
    void Subscribe(string participantId, SubscriptionFilter? filter, Func<Message, Task> handler);

    /// <summary>
    /// Unsubscribes a participant from receiving messages.
    /// </summary>
    /// <param name="participantId">The participant identifier.</param>
    void Unsubscribe(string participantId);
}

