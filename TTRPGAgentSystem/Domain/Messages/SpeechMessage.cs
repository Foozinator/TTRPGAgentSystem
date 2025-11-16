namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Represents in-character dialog/speech from a participant.
/// </summary>
public class SpeechMessage : Message
{
    /// <summary>
    /// Initializes a new instance of the SpeechMessage class.
    /// </summary>
    public SpeechMessage()
    {
        Type = MessageType.Speech;
    }

    /// <summary>
    /// Initializes a new instance of the SpeechMessage class with content.
    /// </summary>
    /// <param name="content">The speech content.</param>
    /// <param name="senderId">The sender's identifier.</param>
    public SpeechMessage(string content, string senderId)
    {
        Type = MessageType.Speech;
        Content = content;
        SenderId = senderId;
    }
}

