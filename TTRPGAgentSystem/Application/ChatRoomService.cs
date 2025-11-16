using System.Linq;
using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Storage;

namespace TTRPGAgentSystem.Application;

/// <summary>
/// Central event bus implementation for the chat room.
/// Routes messages to subscribers, assigns message IDs, and stores history.
/// </summary>
public class ChatRoomService : IChatRoomService
{
    private readonly IMessageStore _messageStore;
    private readonly ILogger<ChatRoomService> _logger;
    private readonly Dictionary<string, (SubscriptionFilter? Filter, Func<Message, Task> Handler)> _subscriptions;
    private readonly object _lock = new();

    /// <summary>
    /// Initializes a new instance of the ChatRoomService class.
    /// </summary>
    /// <param name="messageStore">The message store for persisting messages.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public ChatRoomService(IMessageStore messageStore, ILogger<ChatRoomService> logger)
    {
        _messageStore = messageStore;
        _logger = logger;
        _subscriptions = new Dictionary<string, (SubscriptionFilter?, Func<Message, Task>)>();
    }

    /// <summary>
    /// Publishes a message to the chat room, routing it to all matching subscribers.
    /// </summary>
    /// <param name="message">The message to publish.</param>
    public async Task PublishMessageAsync(Message message)
    {
        // Assign message ID if not already set
        if (message.Id == Guid.Empty)
        {
            message.Id = Guid.NewGuid();
        }

        // Set timestamp if not already set
        if (message.Timestamp == default)
        {
            message.Timestamp = DateTime.UtcNow;
        }

        // Store the message
        await _messageStore.StoreMessageAsync(message);

        _logger.LogDebug("Published message {MessageId} of type {MessageType} from {SenderId}",
            message.Id, message.Type, message.SenderId);

        // Route to subscribers
        List<Func<Message, Task>> handlersToInvoke;
        lock (_lock)
        {
            handlersToInvoke = _subscriptions.Values
                .Where(sub => sub.Filter == null || sub.Filter.Matches(message))
                .Select(sub => sub.Handler)
                .ToList();
        }

        // Invoke handlers asynchronously (fire and forget for non-blocking)
        var tasks = handlersToInvoke.Select(handler => Task.Run(async () =>
        {
            try
            {
                await handler(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in message handler for message {MessageId}", message.Id);
            }
        }));

        await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Retrieves message history based on query parameters.
    /// </summary>
    /// <param name="query">The history query parameters.</param>
    /// <returns>List of messages matching the query.</returns>
    public async Task<IEnumerable<Message>> GetHistoryAsync(HistoryQuery query)
    {
        return await _messageStore.QueryAsync(query);
    }

    /// <summary>
    /// Subscribes a participant to receive messages.
    /// </summary>
    /// <param name="participantId">The participant identifier.</param>
    /// <param name="filter">Optional filter for message types/senders. Null means subscribe to all.</param>
    /// <param name="handler">The message handler function.</param>
    public void Subscribe(string participantId, SubscriptionFilter? filter, Func<Message, Task> handler)
    {
        lock (_lock)
        {
            _subscriptions[participantId] = (filter, handler);
            _logger.LogInformation("Participant {ParticipantId} subscribed with filter {Filter}",
                participantId, filter != null ? "custom" : "all");
        }
    }

    /// <summary>
    /// Unsubscribes a participant from receiving messages.
    /// </summary>
    /// <param name="participantId">The participant identifier.</param>
    public void Unsubscribe(string participantId)
    {
        lock (_lock)
        {
            if (_subscriptions.Remove(participantId))
            {
                _logger.LogInformation("Participant {ParticipantId} unsubscribed", participantId);
            }
        }
    }
}

