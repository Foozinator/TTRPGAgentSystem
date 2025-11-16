namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Represents sharing of documents such as character sheets or notes.
/// </summary>
public class DocumentShareMessage : Message
{
    /// <summary>
    /// The type of document being shared (e.g., "CharacterSheet", "Note", "Map").
    /// </summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>
    /// The document content or reference.
    /// </summary>
    public string DocumentContent { get; set; } = string.Empty;

    /// <summary>
    /// Initializes a new instance of the DocumentShareMessage class.
    /// </summary>
    public DocumentShareMessage()
    {
        Type = MessageType.DocumentShare;
    }

    /// <summary>
    /// Initializes a new instance of the DocumentShareMessage class with document information.
    /// </summary>
    /// <param name="documentType">The type of document.</param>
    /// <param name="documentContent">The document content.</param>
    /// <param name="senderId">The sender's identifier.</param>
    public DocumentShareMessage(string documentType, string documentContent, string senderId)
    {
        Type = MessageType.DocumentShare;
        DocumentType = documentType;
        DocumentContent = documentContent;
        Content = $"Sharing {documentType}";
        SenderId = senderId;
    }
}

