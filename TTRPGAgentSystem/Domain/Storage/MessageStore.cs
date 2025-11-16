using System.Linq;
using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Storage;

/// <summary>
/// In-memory implementation of IMessageStore for MVP.
/// Stores messages in a thread-safe collection and provides query capabilities.
/// </summary>
public class MessageStore : IMessageStore
{
    private readonly List<Message> _messages = new();
    private readonly object _lock = new();
    private readonly ILogger<MessageStore> _logger;

    /// <summary>
    /// Initializes a new instance of the MessageStore class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public MessageStore(ILogger<MessageStore> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Stores a message in the message store.
    /// </summary>
    /// <param name="message">The message to store.</param>
    public Task StoreMessageAsync(Message message)
    {
        lock (_lock)
        {
            _messages.Add(message);
            _logger.LogDebug("Stored message {MessageId} of type {MessageType} from {SenderId}", 
                message.Id, message.Type, message.SenderId);
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// Queries messages based on the provided query parameters.
    /// </summary>
    /// <param name="query">The query parameters.</param>
    /// <returns>List of messages matching the query.</returns>
    public Task<List<Message>> QueryAsync(HistoryQuery query)
    {
        lock (_lock)
        {
            var results = _messages.AsQueryable();

            // Filter by participant
            if (!string.IsNullOrEmpty(query.ParticipantId))
            {
                results = results.Where(m => m.SenderId == query.ParticipantId);
            }

            // Filter by message type
            if (query.MessageType.HasValue)
            {
                results = results.Where(m => m.Type == query.MessageType.Value);
            }

            // Filter by time range
            if (query.StartTime.HasValue)
            {
                results = results.Where(m => m.Timestamp >= query.StartTime.Value);
            }

            if (query.EndTime.HasValue)
            {
                results = results.Where(m => m.Timestamp <= query.EndTime.Value);
            }

            // Filter by thread
            if (query.ThreadRootMessageId.HasValue)
            {
                // Get all messages in the thread (root + children)
                var threadMessages = GetThreadMessages(query.ThreadRootMessageId.Value);
                results = results.Where(m => threadMessages.Contains(m.Id));
            }

            // Exclude placeholders if requested
            if (query.ExcludePlaceholders)
            {
                results = results.Where(m => m.Type != MessageType.Placeholder);
            }

            // Order by timestamp (oldest first)
            results = results.OrderBy(m => m.Timestamp);

            // Apply max results limit
            var list = results.ToList();
            if (query.MaxResults.HasValue && query.MaxResults.Value > 0)
            {
                list = list.Take(query.MaxResults.Value).ToList();
            }

            return Task.FromResult(list);
        }
    }

    /// <summary>
    /// Retrieves a specific message by its ID.
    /// </summary>
    /// <param name="messageId">The message ID.</param>
    /// <returns>The message if found, null otherwise.</returns>
    public Task<Message?> GetMessageAsync(Guid messageId)
    {
        lock (_lock)
        {
            var message = _messages.FirstOrDefault(m => m.Id == messageId);
            return Task.FromResult(message);
        }
    }

    /// <summary>
    /// Retrieves all messages in a thread starting from the root message.
    /// </summary>
    /// <param name="rootMessageId">The root message ID of the thread.</param>
    /// <returns>List of all messages in the thread, including the root.</returns>
    public Task<List<Message>> GetThreadAsync(Guid rootMessageId)
    {
        lock (_lock)
        {
            var threadMessages = GetThreadMessages(rootMessageId);
            var messages = _messages.Where(m => threadMessages.Contains(m.Id))
                .OrderBy(m => m.Timestamp)
                .ToList();
            return Task.FromResult(messages);
        }
    }

    /// <summary>
    /// Recursively collects all message IDs in a thread starting from the root.
    /// </summary>
    /// <param name="rootMessageId">The root message ID.</param>
    /// <returns>Set of message IDs in the thread.</returns>
    private HashSet<Guid> GetThreadMessages(Guid rootMessageId)
    {
        var threadIds = new HashSet<Guid> { rootMessageId };
        var toProcess = new Queue<Guid>();
        toProcess.Enqueue(rootMessageId);

        while (toProcess.Count > 0)
        {
            var currentId = toProcess.Dequeue();
            var children = _messages.Where(m => m.ParentMessageId == currentId).ToList();
            
            foreach (var child in children)
            {
                if (threadIds.Add(child.Id))
                {
                    toProcess.Enqueue(child.Id);
                }
            }
        }

        return threadIds;
    }
}

