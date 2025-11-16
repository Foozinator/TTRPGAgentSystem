namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Represents a request for a dice roll with notation (e.g., "2d6+3").
/// </summary>
public class DiceRollRequestMessage : Message
{
    /// <summary>
    /// The dice notation string (e.g., "1d20+4", "2d6", "3d8-2").
    /// </summary>
    public string DiceNotation { get; set; } = string.Empty;

    /// <summary>
    /// Initializes a new instance of the DiceRollRequestMessage class.
    /// </summary>
    public DiceRollRequestMessage()
    {
        Type = MessageType.DiceRollRequest;
    }

    /// <summary>
    /// Initializes a new instance of the DiceRollRequestMessage class with dice notation.
    /// </summary>
    /// <param name="diceNotation">The dice notation string.</param>
    /// <param name="senderId">The sender's identifier.</param>
    public DiceRollRequestMessage(string diceNotation, string senderId)
    {
        Type = MessageType.DiceRollRequest;
        DiceNotation = diceNotation;
        Content = $"Rolling {diceNotation}";
        SenderId = senderId;
    }
}

