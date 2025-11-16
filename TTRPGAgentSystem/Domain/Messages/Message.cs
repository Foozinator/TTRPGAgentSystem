namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Base class for all messages in the TTRPG agent system.
/// Provides common properties for message identification, threading, and routing.
/// </summary>
public abstract class Message
{
    /// <summary>
    /// Unique identifier assigned by ChatRoomService when the message is published.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier of the participant who sent this message.
    /// </summary>
    public string SenderId { get; set; } = string.Empty;

    /// <summary>
    /// Discriminator enum indicating the concrete message type.
    /// </summary>
    public MessageType Type { get; set; }

    /// <summary>
    /// The message payload/content.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when the message was created.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Optional parent message ID for threading. Null indicates this is a main thread message.
    /// </summary>
    public Guid? ParentMessageId { get; set; }

    /// <summary>
    /// Optional list of recipient IDs for targeted delivery. Null means broadcast to all participants.
    /// </summary>
    public List<string>? RecipientIds { get; set; }

    /// <summary>
    /// Initializes a new instance of the Message class.
    /// </summary>
    protected Message()
    {
        Id = Guid.NewGuid();
        Timestamp = DateTime.UtcNow;
    }
}

