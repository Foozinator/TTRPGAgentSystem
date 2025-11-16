using System.Linq;
using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Participants;

/// <summary>
/// Service that subscribes to DiceRollRequestMessage and generates random results.
/// Publishes DiceRollResultMessage back to the chat room.
/// </summary>
public class DiceRollerService : IParticipantService
{
    private const string DiceRollerParticipantId = "DiceRoller";
    private readonly IChatRoomService _chatRoomService;
    private readonly ILogger<DiceRollerService> _logger;
    private readonly Random _random;

    /// <summary>
    /// Gets the participant identifier (always "DiceRoller").
    /// </summary>
    public string ParticipantId => DiceRollerParticipantId;

    /// <summary>
    /// Initializes a new instance of the DiceRollerService class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service.</param>
    /// <param name="logger">Logger instance.</param>
    public DiceRollerService(IChatRoomService chatRoomService, ILogger<DiceRollerService> logger)
    {
        _chatRoomService = chatRoomService;
        _logger = logger;
        _random = new Random();
    }

    /// <summary>
    /// Initializes the dice roller service and subscribes to dice roll requests.
    /// </summary>
    public async Task InitializeAsync()
    {
        // Subscribe only to dice roll request messages
        var filter = new Application.SubscriptionFilter
        {
            MessageTypes = new List<MessageType> { MessageType.DiceRollRequest }
        };

        _chatRoomService.Subscribe(ParticipantId, filter, OnMessageReceivedAsync);
        _logger.LogInformation("DiceRoller initialized and subscribed to dice roll requests");
        await Task.CompletedTask;
    }

    /// <summary>
    /// Handles a received dice roll request message.
    /// </summary>
    /// <param name="message">The dice roll request message.</param>
    public async Task OnMessageReceivedAsync(Message message)
    {
        if (message is not DiceRollRequestMessage diceRequest)
        {
            return;
        }

        _logger.LogDebug("Processing dice roll request: {DiceNotation}", diceRequest.DiceNotation);

        try
        {
            var result = RollDice(diceRequest.DiceNotation);
            var resultMessage = new DiceRollResultMessage(
                diceRequest.DiceNotation,
                result.IndividualRolls,
                result.FinalResult,
                diceRequest.Id,
                ParticipantId);

            await _chatRoomService.PublishMessageAsync(resultMessage);
            _logger.LogDebug("Published dice roll result: {Result}", resultMessage.Content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing dice roll request: {DiceNotation}", diceRequest.DiceNotation);
        }
    }

    /// <summary>
    /// Parses dice notation and rolls the dice.
    /// Supports formats like "1d20+4", "2d6", "3d8-2".
    /// </summary>
    /// <param name="notation">The dice notation string.</param>
    /// <returns>Roll result with individual rolls and final result.</returns>
    private (List<int> IndividualRolls, int FinalResult) RollDice(string notation)
    {
        // Parse dice notation: XdY+Z or XdY-Z or XdY
        var match = System.Text.RegularExpressions.Regex.Match(
            notation,
            @"(\d+)d(\d+)([+-]\d+)?");

        if (!match.Success)
        {
            throw new ArgumentException($"Invalid dice notation: {notation}");
        }

        var count = int.Parse(match.Groups[1].Value);
        var sides = int.Parse(match.Groups[2].Value);
        var modifier = match.Groups[3].Success ? int.Parse(match.Groups[3].Value) : 0;

        var rolls = new List<int>();
        for (int i = 0; i < count; i++)
        {
            rolls.Add(_random.Next(1, sides + 1));
        }

        var finalResult = rolls.Sum() + modifier;
        return (rolls, finalResult);
    }
}

