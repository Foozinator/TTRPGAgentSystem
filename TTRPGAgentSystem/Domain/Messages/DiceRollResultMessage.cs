namespace TTRPGAgentSystem.Domain.Messages;

/// <summary>
/// Represents the result of a dice roll with breakdown.
/// </summary>
public class DiceRollResultMessage : Message
{
    /// <summary>
    /// The original dice notation that was rolled.
    /// </summary>
    public string DiceNotation { get; set; } = string.Empty;

    /// <summary>
    /// Individual die results (e.g., [15, 4] for "2d6").
    /// </summary>
    public List<int> IndividualRolls { get; set; } = new();

    /// <summary>
    /// The final calculated result including modifiers.
    /// </summary>
    public int FinalResult { get; set; }

    /// <summary>
    /// The request message ID that this result corresponds to.
    /// </summary>
    public Guid RequestMessageId { get; set; }

    /// <summary>
    /// Initializes a new instance of the DiceRollResultMessage class.
    /// </summary>
    public DiceRollResultMessage()
    {
        Type = MessageType.DiceRollResult;
    }

    /// <summary>
    /// Initializes a new instance of the DiceRollResultMessage class with roll results.
    /// </summary>
    /// <param name="diceNotation">The dice notation that was rolled.</param>
    /// <param name="individualRolls">Individual die results.</param>
    /// <param name="finalResult">The final calculated result.</param>
    /// <param name="requestMessageId">The ID of the request message.</param>
    /// <param name="senderId">The sender's identifier (typically "DiceRoller").</param>
    public DiceRollResultMessage(string diceNotation, List<int> individualRolls, int finalResult, Guid requestMessageId, string senderId)
    {
        Type = MessageType.DiceRollResult;
        DiceNotation = diceNotation;
        IndividualRolls = individualRolls;
        FinalResult = finalResult;
        RequestMessageId = requestMessageId;
        SenderId = senderId;
        
        // Format content as breakdown: "1d20(15)+4=19"
        var rollsStr = string.Join(", ", IndividualRolls.Select(r => r.ToString()));
        Content = $"{DiceNotation} ({rollsStr}) = {FinalResult}";
    }
}

