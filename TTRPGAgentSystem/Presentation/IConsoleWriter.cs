using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Presentation;

/// <summary>
/// Interface for writing messages to the console.
/// </summary>
public interface IConsoleWriter
{
    /// <summary>
    /// Writes a message to the console.
    /// </summary>
    /// <param name="message">The message to write.</param>
    /// <param name="isThreaded">Whether the message is part of a thread.</param>
    Task WriteMessageAsync(Message message, bool isThreaded = false);

    /// <summary>
    /// Starts listening to the chat room service for messages to display.
    /// </summary>
    Task StartAsync(CancellationToken cancellationToken = default);
}

