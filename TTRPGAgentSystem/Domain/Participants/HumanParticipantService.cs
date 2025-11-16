using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Pipeline;

namespace TTRPGAgentSystem.Domain.Participants;

/// <summary>
/// Service for human participants that converts console input to messages.
/// </summary>
public class HumanParticipantService : ParticipantService
{
    private const string HumanParticipantId = "Human";

    /// <summary>
    /// Gets the participant identifier (always "Human").
    /// </summary>
    public override string ParticipantId => HumanParticipantId;

    /// <summary>
    /// Initializes a new instance of the HumanParticipantService class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service.</param>
    /// <param name="pipeline">The HumanInputPipeline for processing messages.</param>
    /// <param name="logger">Logger instance.</param>
    public HumanParticipantService(
        IChatRoomService chatRoomService,
        HumanInputPipeline pipeline,
        ILogger<HumanParticipantService> logger)
        : base(chatRoomService, pipeline, logger)
    {
    }

    /// <summary>
    /// Publishes a message from human input.
    /// </summary>
    /// <param name="content">The message content.</param>
    public async Task SendMessageAsync(string content)
    {
        var message = new SpeechMessage(content, ParticipantId);
        await PublishMessageAsync(message);
    }
}

