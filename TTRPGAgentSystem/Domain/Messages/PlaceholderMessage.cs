namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Represents a placeholder message indicating processing is in progress (e.g., "thinking...").
/// Used to show that an agent is processing a message before publishing the final response.
/// </summary>
public class PlaceholderMessage : Message
{
    /// <summary>
    /// Initializes a new instance of the PlaceholderMessage class.
    /// </summary>
    public PlaceholderMessage()
    {
        Type = MessageType.Placeholder;
        Content = "thinking...";
    }

    /// <summary>
    /// Initializes a new instance of the PlaceholderMessage class with custom content.
    /// </summary>
    /// <param name="content">The placeholder content (defaults to "thinking...").</param>
    /// <param name="senderId">The sender's identifier.</param>
    public PlaceholderMessage(string content, string senderId)
    {
        Type = MessageType.Placeholder;
        Content = content;
        SenderId = senderId;
    }
}

