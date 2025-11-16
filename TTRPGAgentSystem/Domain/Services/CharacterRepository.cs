using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// File-based character repository implementation for MVP.
/// Stores character sheets as JSON files in a characters directory.
/// </summary>
public class CharacterRepository : ICharacterRepository
{
    private readonly string _charactersDirectory;
    private readonly ILogger<CharacterRepository> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initializes a new instance of the CharacterRepository class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public CharacterRepository(ILogger<CharacterRepository> logger)
    {
        _logger = logger;
        _charactersDirectory = Path.Combine(Directory.GetCurrentDirectory(), "characters");
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Ensure characters directory exists
        if (!Directory.Exists(_charactersDirectory))
        {
            Directory.CreateDirectory(_charactersDirectory);
        }
    }

    /// <summary>
    /// Loads a character sheet by character ID.
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <returns>The character sheet if found.</returns>
    public async Task<CharacterSheet> LoadCharacterAsync(string characterId)
    {
        var filePath = GetCharacterFilePath(characterId);

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("Character file not found: {FilePath}. Creating default character.", filePath);
            var defaultSheet = new CharacterSheet
            {
                CharacterId = characterId,
                Name = characterId,
                Description = "A character in the TTRPG world.",
                Personality = "Adventurous and curious.",
                Backstory = "A hero seeking adventure."
            };
            await SaveCharacterAsync(characterId, defaultSheet);
            return defaultSheet;
        }

        var json = await File.ReadAllTextAsync(filePath);
        var sheet = JsonSerializer.Deserialize<CharacterSheet>(json, _jsonOptions);

        if (sheet == null)
        {
            throw new InvalidOperationException($"Failed to deserialize character sheet from {filePath}");
        }

        _logger.LogDebug("Loaded character {CharacterId} from {FilePath}", characterId, filePath);
        return sheet;
    }

    /// <summary>
    /// Saves a character sheet.
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <param name="sheet">The character sheet to save.</param>
    public async Task SaveCharacterAsync(string characterId, CharacterSheet sheet)
    {
        var filePath = GetCharacterFilePath(characterId);
        var json = JsonSerializer.Serialize(sheet, _jsonOptions);
        await File.WriteAllTextAsync(filePath, json);
        _logger.LogDebug("Saved character {CharacterId} to {FilePath}", characterId, filePath);
    }

    /// <summary>
    /// Formats a character sheet for inclusion in LLM prompts.
    /// </summary>
    /// <param name="sheet">The character sheet to format.</param>
    /// <returns>Formatted string representation.</returns>
    public Task<string> FormatForPromptAsync(CharacterSheet sheet)
    {
        var formatted = $@"Character: {sheet.Name}
Description: {sheet.Description}
Personality: {sheet.Personality}
Backstory: {sheet.Backstory}";

        if (sheet.Stats.Count > 0)
        {
            formatted += "\n\nStats:";
            foreach (var stat in sheet.Stats)
            {
                formatted += $"\n  {stat.Key}: {stat.Value}";
            }
        }

        return Task.FromResult(formatted);
    }

    /// <summary>
    /// Gets the file path for a character ID.
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <returns>The file path.</returns>
    private string GetCharacterFilePath(string characterId)
    {
        // Sanitize character ID for filename
        var safeId = string.Join("_", characterId.Split(Path.GetInvalidFileNameChars()));
        return Path.Combine(_charactersDirectory, $"{safeId}.json");
    }
}

