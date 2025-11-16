namespace TTRPGAgentSystem.Domain.Storage;

/// <summary>
/// Query parameters for filtering message history.
/// </summary>
public class HistoryQuery
{
    /// <summary>
    /// Optional participant ID to filter by sender.
    /// </summary>
    public string? ParticipantId { get; set; }

    /// <summary>
    /// Optional message type filter.
    /// </summary>
    public Messages.MessageType? MessageType { get; set; }

    /// <summary>
    /// Optional start time for time range filtering.
    /// </summary>
    public DateTime? StartTime { get; set; }

    /// <summary>
    /// Optional end time for time range filtering.
    /// </summary>
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// Optional thread root message ID to get all messages in a thread.
    /// </summary>
    public Guid? ThreadRootMessageId { get; set; }

    /// <summary>
    /// Maximum number of messages to return (for pagination).
    /// </summary>
    public int? MaxResults { get; set; }

    /// <summary>
    /// Whether to exclude placeholder messages from results.
    /// </summary>
    public bool ExcludePlaceholders { get; set; } = false;
}

