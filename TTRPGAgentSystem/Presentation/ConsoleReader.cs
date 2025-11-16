using System.Linq;

namespace TTRPGAgentSystem.Presentation;

/// <summary>
/// Console reader implementation for reading user input.
/// </summary>
public class ConsoleReader : IConsoleReader
{
    /// <summary>
    /// Reads a line of input from the console (blocking).
    /// </summary>
    /// <returns>The input string.</returns>
    public Task<string> ReadInputAsync()
    {
        return Task.FromResult(Console.ReadLine() ?? string.Empty);
    }

    /// <summary>
    /// Attempts to parse a command from input.
    /// Commands start with "/" (e.g., "/help", "/exit").
    /// </summary>
    /// <param name="input">The input string.</param>
    /// <param name="command">The parsed command if successful.</param>
    /// <returns>True if a command was parsed.</returns>
    public bool TryParseCommand(string input, out Command command)
    {
        command = new Command();

        if (string.IsNullOrWhiteSpace(input) || !input.StartsWith("/"))
        {
            return false;
        }

        var parts = input.Substring(1).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return false;
        }

        command.Name = parts[0].ToLowerInvariant();
        command.Arguments = parts.Skip(1).ToList();
        return true;
    }
}

