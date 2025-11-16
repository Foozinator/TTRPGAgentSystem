using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline;

/// <summary>
/// Minimal pipeline for human input - just publishes the message directly.
/// </summary>
public class HumanInputPipeline : MessagePipeline
{
    private readonly IChatRoomService _chatRoomService;

    /// <summary>
    /// Initializes a new instance of the HumanInputPipeline class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service.</param>
    /// <param name="logger">Logger instance.</param>
    public HumanInputPipeline(IChatRoomService chatRoomService, ILogger<HumanInputPipeline> logger)
        : base(logger)
    {
        _chatRoomService = chatRoomService;
    }

    /// <summary>
    /// Initializes stages - human input pipeline has no stages, just publishes directly.
    /// </summary>
    protected override void InitializeStages()
    {
        // Human input pipeline is minimal - messages are published directly
        // This is handled in HumanParticipantService
    }

    /// <summary>
    /// Processes a message by publishing it directly to the chat room.
    /// </summary>
    /// <param name="message">The message to process.</param>
    public override async Task ProcessMessageAsync(Message message, string? participantId = null )
    {
        await _chatRoomService.PublishMessageAsync(message);
    }
}

