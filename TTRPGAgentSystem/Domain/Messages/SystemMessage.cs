namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Represents system messages for scene transitions, notifications, etc.
/// </summary>
public class SystemMessage : Message
{
    /// <summary>
    /// The system event type (e.g., "SceneTransition", "Notification", "Error").
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Initializes a new instance of the SystemMessage class.
    /// </summary>
    public SystemMessage()
    {
        Type = MessageType.System;
    }

    /// <summary>
    /// Initializes a new instance of the SystemMessage class with event information.
    /// </summary>
    /// <param name="eventType">The system event type.</param>
    /// <param name="content">The message content.</param>
    /// <param name="senderId">The sender's identifier (typically "System").</param>
    public SystemMessage(string eventType, string content, string senderId)
    {
        Type = MessageType.System;
        EventType = eventType;
        Content = content;
        SenderId = senderId;
    }
}

