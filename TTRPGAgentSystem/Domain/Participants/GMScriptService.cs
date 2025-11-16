using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Pipeline;

namespace TTRPGAgentSystem.Domain.Participants;

/// <summary>
/// Service for GM script that reads from a script file and publishes narration messages.
/// </summary>
public class GMScriptService : ParticipantService
{
    private const string GMParticipantId = "GM";

    /// <summary>
    /// Gets the participant identifier (always "GM").
    /// </summary>
    public override string ParticipantId => GMParticipantId;

    /// <summary>
    /// Initializes a new instance of the GMScriptService class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service.</param>
    /// <param name="pipeline">The GMScriptPipeline for processing messages.</param>
    /// <param name="logger">Logger instance.</param>
    public GMScriptService(
        IChatRoomService chatRoomService,
        GMScriptPipeline pipeline,
        ILogger<GMScriptService> logger)
        : base(chatRoomService, pipeline, logger)
    {
    }
}

