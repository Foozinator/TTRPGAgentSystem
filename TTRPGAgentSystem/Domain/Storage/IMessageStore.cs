using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Storage;

/// <summary>
/// Interface for message storage and retrieval operations.
/// </summary>
public interface IMessageStore
{
    /// <summary>
    /// Stores a message in the message store.
    /// </summary>
    /// <param name="message">The message to store.</param>
    Task StoreMessageAsync(Message message);

    /// <summary>
    /// Queries messages based on the provided query parameters.
    /// </summary>
    /// <param name="query">The query parameters.</param>
    /// <returns>List of messages matching the query.</returns>
    Task<List<Message>> QueryAsync(HistoryQuery query);

    /// <summary>
    /// Retrieves a specific message by its ID.
    /// </summary>
    /// <param name="messageId">The message ID.</param>
    /// <returns>The message if found, null otherwise.</returns>
    Task<Message?> GetMessageAsync(Guid messageId);

    /// <summary>
    /// Retrieves all messages in a thread starting from the root message.
    /// </summary>
    /// <param name="rootMessageId">The root message ID of the thread.</param>
    /// <returns>List of all messages in the thread, including the root.</returns>
    Task<List<Message>> GetThreadAsync(Guid rootMessageId);
}

