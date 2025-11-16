namespace TTRPGAgentSystem.Application;

/// <summary>
/// Interface for coordinating participant initialization and lifecycle.
/// </summary>
public interface IParticipantCoordinator
{
    /// <summary>
    /// Initializes all registered participants.
    /// </summary>
    Task InitializeAllAsync();
}

