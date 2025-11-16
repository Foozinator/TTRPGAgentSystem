using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Participants;

/// <summary>
/// Interface for participant services that can send and receive messages.
/// </summary>
public interface IParticipantService
{
    /// <summary>
    /// Gets the participant identifier.
    /// </summary>
    string ParticipantId { get; }

    /// <summary>
    /// Initializes the participant service and subscribes to the chat room.
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// Handles a received message.
    /// </summary>
    /// <param name="message">The received message.</param>
    Task OnMessageReceivedAsync(Message message);
}

