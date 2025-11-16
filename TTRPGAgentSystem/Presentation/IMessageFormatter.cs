using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Presentation;

/// <summary>
/// Interface for formatting messages for console display.
/// </summary>
public interface IMessageFormatter
{
    /// <summary>
    /// Formats a single message for display.
    /// </summary>
    /// <param name="message">The message to format.</param>
    /// <param name="includeThread">Whether to include thread information.</param>
    /// <returns>Formatted string.</returns>
    string Format(Message message, bool includeThread = false);

    /// <summary>
    /// Formats a message thread tree for display.
    /// </summary>
    /// <param name="thread">List of messages in the thread.</param>
    /// <returns>Formatted string representation of the thread.</returns>
    string FormatThread(List<Message> thread);
}

