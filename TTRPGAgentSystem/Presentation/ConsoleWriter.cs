using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Presentation;

/// <summary>
/// Console writer implementation that subscribes to ChatRoomService and displays all messages.
/// </summary>
public class ConsoleWriter : IConsoleWriter
{
    private readonly IChatRoomService _chatRoomService;
    private readonly IMessageFormatter _formatter;
    private readonly ILogger<ConsoleWriter> _logger;

    /// <summary>
    /// Initializes a new instance of the ConsoleWriter class.
    /// </summary>
    /// <param name="chatRoomService">The chat room service to subscribe to.</param>
    /// <param name="formatter">The message formatter.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public ConsoleWriter(
        IChatRoomService chatRoomService,
        IMessageFormatter formatter,
        ILogger<ConsoleWriter> logger)
    {
        _chatRoomService = chatRoomService;
        _formatter = formatter;
        _logger = logger;
    }

    /// <summary>
    /// Starts listening to the chat room service for messages to display.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        // Subscribe to all messages
        _chatRoomService.Subscribe("ConsoleWriter", null, async message =>
        {
            await WriteMessageAsync(message);
        });

        _logger.LogInformation("ConsoleWriter started and subscribed to chat room");
        return Task.CompletedTask;
    }

    /// <summary>
    /// Writes a message to the console.
    /// </summary>
    /// <param name="message">The message to write.</param>
    /// <param name="isThreaded">Whether the message is part of a thread.</param>
    public Task WriteMessageAsync(Message message, bool isThreaded = false)
    {
        var formatted = _formatter.Format(message, isThreaded);
        Console.WriteLine(formatted);
        return Task.CompletedTask;
    }
}

