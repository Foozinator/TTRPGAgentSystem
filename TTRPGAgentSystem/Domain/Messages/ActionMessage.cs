namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Represents a character action description (e.g., "I draw my sword").
/// </summary>
public class ActionMessage : Message
{
    /// <summary>
    /// Initializes a new instance of the ActionMessage class.
    /// </summary>
    public ActionMessage()
    {
        Type = MessageType.Action;
    }

    /// <summary>
    /// Initializes a new instance of the ActionMessage class with content.
    /// </summary>
    /// <param name="content">The action description.</param>
    /// <param name="senderId">The sender's identifier.</param>
    public ActionMessage(string content, string senderId)
    {
        Type = MessageType.Action;
        Content = content;
        SenderId = senderId;
    }
}

