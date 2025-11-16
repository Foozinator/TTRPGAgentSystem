namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Enumeration of message types used to discriminate between different message subclasses.
/// </summary>
public enum MessageType
{
    /// <summary>
    /// In-character dialog/speech from a participant.
    /// </summary>
    Speech,

    /// <summary>
    /// Character action description (e.g., "I draw my sword").
    /// </summary>
    Action,

    /// <summary>
    /// Request for a dice roll with notation (e.g., "2d6+3").
    /// </summary>
    DiceRollRequest,

    /// <summary>
    /// Result of a dice roll with breakdown.
    /// </summary>
    DiceRollResult,

    /// <summary>
    /// Placeholder message indicating processing is in progress (e.g., "thinking...").
    /// </summary>
    Placeholder,

    /// <summary>
    /// Sharing of documents such as character sheets or notes.
    /// </summary>
    DocumentShare,

    /// <summary>
    /// Private communication to specific participants.
    /// </summary>
    Whisper,

    /// <summary>
    /// System messages for scene transitions, notifications, etc.
    /// </summary>
    System
}

