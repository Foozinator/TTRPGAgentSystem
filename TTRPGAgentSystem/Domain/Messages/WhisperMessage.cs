namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Represents private communication to specific participants.
/// </summary>
public class WhisperMessage : Message
{
    /// <summary>
    /// Initializes a new instance of the WhisperMessage class.
    /// </summary>
    public WhisperMessage()
    {
        Type = MessageType.Whisper;
    }

    /// <summary>
    /// Initializes a new instance of the WhisperMessage class with content and recipients.
    /// </summary>
    /// <param name="content">The whisper content.</param>
    /// <param name="senderId">The sender's identifier.</param>
    /// <param name="recipientIds">List of recipient participant IDs.</param>
    public WhisperMessage(string content, string senderId, List<string> recipientIds)
    {
        Type = MessageType.Whisper;
        Content = content;
        SenderId = senderId;
        RecipientIds = recipientIds ?? new List<string>();
    }
}

