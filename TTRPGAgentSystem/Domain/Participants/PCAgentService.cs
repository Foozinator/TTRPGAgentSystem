using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Pipeline;

namespace TTRPGAgentSystem.Domain.Participants;

/// <summary>
/// Service for PC (Player Character) agents that use AI to manage their own memory and character state.
/// </summary>
public class PCAgentService : ParticipantService
{
    private readonly string _characterId;

    /// <summary>
    /// Gets the participant identifier (same as character ID).
    /// </summary>
    public override string ParticipantId => _characterId;

    /// <summary>
    /// Initializes the PC agent and subscribes only to GM/Human speech messages.
    /// </summary>
    public override async Task InitializeAsync()
    {
        var filter = new Application.SubscriptionFilter
        {
            MessageTypes = new List<Domain.Messages.MessageType> { Domain.Messages.MessageType.Speech },
            SenderIds = new List<string> { "GM", "Human" }
        };

        ChatRoomService.Subscribe(ParticipantId, filter, OnMessageReceivedAsync);
        Logger.LogInformation("Participant {ParticipantId} initialized and subscribed with GM/Human speech filter", ParticipantId);
        await Task.CompletedTask;
    }

    /// <summary>
    /// Initializes a new instance of the PCAgentService class.
    /// </summary>
    /// <param name="characterId">The character ID for this agent.</param>
    /// <param name="chatRoomService">The chat room service.</param>
    /// <param name="pipeline">The PCAgentPipeline for processing messages.</param>
    /// <param name="logger">Logger instance.</param>
    public PCAgentService(
        string characterId,
        IChatRoomService chatRoomService,
        PCAgentPipeline pipeline,
        ILogger<PCAgentService> logger)
        : base(chatRoomService, pipeline, logger)
    {
        _characterId = characterId;
    }
}

