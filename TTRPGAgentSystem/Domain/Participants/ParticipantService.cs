using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Pipeline;

namespace TTRPGAgentSystem.Domain.Participants;

/// <summary>
/// Abstract base class for all participant services.
/// Provides common functionality for subscribing to ChatRoomService and processing messages through pipelines.
/// </summary>
public abstract class ParticipantService : IParticipantService
{
    protected readonly IChatRoomService ChatRoomService;
    protected readonly IMessagePipeline Pipeline;
    protected readonly ILogger<ParticipantService> Logger;

    /// <summary>
    /// Gets the participant identifier.
    /// </summary>
    public abstract string ParticipantId { get; }

    /// <summary>
    /// Initializes a new instance of the ParticipantService class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service.</param>
    /// <param name="pipeline">The message pipeline for processing messages.</param>
    /// <param name="logger">Logger instance.</param>
    protected ParticipantService(
        IChatRoomService chatRoomService,
        IMessagePipeline pipeline,
        ILogger<ParticipantService> logger)
    {
        ChatRoomService = chatRoomService;
        Pipeline = pipeline;
        Logger = logger;
    }

    /// <summary>
    /// Initializes the participant service and subscribes to the chat room.
    /// </summary>
    public virtual async Task InitializeAsync()
    {
        ChatRoomService.Subscribe(ParticipantId, null, OnMessageReceivedAsync);
        Logger.LogInformation("Participant {ParticipantId} initialized and subscribed", ParticipantId);
        await Task.CompletedTask;
    }

    /// <summary>
    /// Handles a received message by processing it through the pipeline.
    /// </summary>
    /// <param name="message">The received message.</param>
    public virtual async Task OnMessageReceivedAsync(Message message)
    {
        // Don't process our own messages
        if (message.SenderId == ParticipantId)
        {
            return;
        }

        // Don't process placeholder messages - they're just indicators of processing in progress
        if (message.Type == MessageType.Placeholder)
        {
            Logger.LogDebug("Participant {ParticipantId} skipping placeholder message {MessageId} from {SenderId}",
                ParticipantId, message.Id, message.SenderId);
            return;
        }

        Logger.LogDebug("Participant {ParticipantId} received message {MessageId} from {SenderId}",
            ParticipantId, message.Id, message.SenderId);

        // Pass ParticipantId to pipeline so responses are published with correct SenderId
        await Pipeline.ProcessMessageAsync(message, ParticipantId);
    }

    /// <summary>
    /// Helper method to publish a message via the chat room service.
    /// </summary>
    /// <param name="message">The message to publish.</param>
    protected async Task PublishMessageAsync(Message message)
    {
        message.SenderId = ParticipantId;
        await ChatRoomService.PublishMessageAsync(message);
    }
}

