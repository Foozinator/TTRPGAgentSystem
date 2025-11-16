namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Character sheet data model.
/// </summary>
public class CharacterSheet
{
    /// <summary>
    /// Unique identifier for the character.
    /// </summary>
    public string CharacterId { get; set; } = string.Empty;

    /// <summary>
    /// Character name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Character description and background.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Character personality traits.
    /// </summary>
    public string Personality { get; set; } = string.Empty;

    /// <summary>
    /// Character backstory.
    /// </summary>
    public string Backstory { get; set; } = string.Empty;

    /// <summary>
    /// Character statistics and abilities (JSON or structured data).
    /// </summary>
    public Dictionary<string, object> Stats { get; set; } = new();

    /// <summary>
    /// Additional character data as key-value pairs.
    /// </summary>
    public Dictionary<string, object> AdditionalData { get; set; } = new();
}

/// <summary>
/// Interface for character sheet storage and retrieval.
/// </summary>
public interface ICharacterRepository
{
    /// <summary>
    /// Loads a character sheet by character ID.
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <returns>The character sheet if found.</returns>
    Task<CharacterSheet> LoadCharacterAsync(string characterId);

    /// <summary>
    /// Saves a character sheet.
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <param name="sheet">The character sheet to save.</param>
    Task SaveCharacterAsync(string characterId, CharacterSheet sheet);

    /// <summary>
    /// Formats a character sheet for inclusion in LLM prompts.
    /// </summary>
    /// <param name="sheet">The character sheet to format.</param>
    /// <returns>Formatted string representation.</returns>
    Task<string> FormatForPromptAsync(CharacterSheet sheet);
}

