namespace TTRPGAgentSystem.Presentation;

/// <summary>
/// Interface for reading input from the console.
/// </summary>
public interface IConsoleReader
{
    /// <summary>
    /// Reads a line of input from the console (blocking).
    /// </summary>
    /// <returns>The input string.</returns>
    Task<string> ReadInputAsync();

    /// <summary>
    /// Attempts to parse a command from input.
    /// </summary>
    /// <param name="input">The input string.</param>
    /// <param name="command">The parsed command if successful.</param>
    /// <returns>True if a command was parsed.</returns>
    bool TryParseCommand(string input, out Command command);
}

/// <summary>
/// Represents a console command.
/// </summary>
public class Command
{
    /// <summary>
    /// The command name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Command arguments.
    /// </summary>
    public List<string> Arguments { get; set; } = new();
}

