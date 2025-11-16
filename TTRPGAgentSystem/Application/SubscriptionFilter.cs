using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Application;

/// <summary>
/// Filter for message subscriptions to allow participants to subscribe to specific message types.
/// </summary>
public class SubscriptionFilter
{
    /// <summary>
    /// List of message types to subscribe to. Null means subscribe to all types.
    /// </summary>
    public List<MessageType>? MessageTypes { get; set; }

    /// <summary>
    /// List of sender IDs to filter by. Null means accept messages from all senders.
    /// </summary>
    public List<string>? SenderIds { get; set; }

    /// <summary>
    /// Determines if a message matches this filter.
    /// </summary>
    /// <param name="message">The message to check.</param>
    /// <returns>True if the message matches the filter.</returns>
    public bool Matches(Message message)
    {
        // Check message type filter
        if (MessageTypes != null && MessageTypes.Count > 0 && !MessageTypes.Contains(message.Type))
        {
            return false;
        }

        // Check sender filter
        if (SenderIds != null && SenderIds.Count > 0 && !SenderIds.Contains(message.SenderId))
        {
            return false;
        }

        return true;
    }
}

