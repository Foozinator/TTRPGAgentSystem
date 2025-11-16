using System.Linq;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Presentation;

/// <summary>
/// Message formatter implementation with colors and formatting for console display.
/// </summary>
public class MessageFormatter : IMessageFormatter
{
    /// <summary>
    /// Formats a single message for display.
    /// </summary>
    /// <param name="message">The message to format.</param>
    /// <param name="includeThread">Whether to include thread information.</param>
    /// <returns>Formatted string.</returns>
    public string Format(Message message, bool includeThread = false)
    {
        var prefix = GetMessagePrefix(message);
        var content = message.Content;
        var timestamp = message.Timestamp.ToString("HH:mm:ss");

        var formatted = $"[{timestamp}] {prefix} {content}";

        if (includeThread && message.ParentMessageId.HasValue)
        {
            formatted += $" (thread: {message.ParentMessageId.Value})";
        }

        return formatted;
    }

    /// <summary>
    /// Formats a message thread tree for display.
    /// </summary>
    /// <param name="thread">List of messages in the thread.</param>
    /// <returns>Formatted string representation of the thread.</returns>
    public string FormatThread(List<Message> thread)
    {
        if (thread.Count == 0)
        {
            return string.Empty;
        }

        var root = thread.FirstOrDefault(m => m.ParentMessageId == null) ?? thread[0];
        var formatted = Format(root, false) + "\n";

        // Add child messages indented
        var children = thread.Where(m => m.ParentMessageId == root.Id).ToList();
        foreach (var child in children)
        {
            formatted += $"  └─ {Format(child, false)}\n";
        }

        return formatted;
    }

    /// <summary>
    /// Gets a formatted prefix for a message based on its type and sender.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <returns>Formatted prefix string.</returns>
    private string GetMessagePrefix(Message message)
    {
        // Format PC agent messages as "PC Agent(PC1)" instead of just "PC1"
        var senderDisplay = FormatSenderId(message.SenderId);

        return message.Type switch
        {
            MessageType.Speech => $"[{senderDisplay}]",
            MessageType.Action => $"*{senderDisplay}*",
            MessageType.DiceRollRequest => $"[{senderDisplay}] 🎲",
            MessageType.DiceRollResult => $"[{senderDisplay}] 🎲",
            MessageType.Placeholder => $"[{senderDisplay}] ...",
            MessageType.System => $"[SYSTEM]",
            MessageType.Whisper => $"[{senderDisplay} → {string.Join(",", message.RecipientIds ?? new List<string>())}]",
            MessageType.DocumentShare => $"[{senderDisplay}] 📄",
            _ => $"[{senderDisplay}]"
        };
    }

    /// <summary>
    /// Formats a sender ID for display, converting PC agent IDs to "PC Agent(PC1)" format.
    /// </summary>
    /// <param name="senderId">The sender identifier.</param>
    /// <returns>Formatted sender display string.</returns>
    private string FormatSenderId(string senderId)
    {
        // Check if this is a PC agent (starts with "PC")
        if (senderId.StartsWith("PC", StringComparison.OrdinalIgnoreCase))
        {
            return $"PC Agent({senderId})";
        }

        // Return other sender IDs as-is
        return senderId;
    }
}

