using System.Linq;
using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Participants;

namespace TTRPGAgentSystem.Application;

/// <summary>
/// Coordinates initialization of all participant services.
/// </summary>
public class ParticipantCoordinator : IParticipantCoordinator
{
    private readonly IEnumerable<IParticipantService> _participants;
    private readonly ILogger<ParticipantCoordinator> _logger;

    /// <summary>
    /// Initializes a new instance of the ParticipantCoordinator class.
    /// </summary>
    /// <param name="participants">Collection of all participant services.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public ParticipantCoordinator(
        IEnumerable<IParticipantService> participants,
        ILogger<ParticipantCoordinator> logger)
    {
        _participants = participants;
        _logger = logger;
    }

    /// <summary>
    /// Initializes all registered participants.
    /// </summary>
    public async Task InitializeAllAsync()
    {
        _logger.LogInformation("Initializing {Count} participants", _participants.Count());

        var tasks = _participants.Select(p => p.InitializeAsync());
        await Task.WhenAll(tasks);

        _logger.LogInformation("All participants initialized");
    }
}

