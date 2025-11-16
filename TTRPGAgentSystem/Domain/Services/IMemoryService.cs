using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Interface for memory management services including context compression and retrieval.
/// </summary>
public interface IMemoryService
{
    /// <summary>
    /// Compresses a conversation transcript into a summary using LLM.
    /// </summary>
    /// <param name="transcript">List of messages to compress.</param>
    /// <returns>Compressed summary text.</returns>
    Task<string> CompressContextAsync(List<Message> transcript);

    /// <summary>
    /// Stores a scene summary in the vector database for later retrieval.
    /// </summary>
    /// <param name="summary">The summary text to store.</param>
    /// <param name="metadata">Additional metadata to associate with the summary.</param>
    Task StoreSceneSummaryAsync(string summary, Dictionary<string, object> metadata);

    /// <summary>
    /// Retrieves relevant memories from past scenes using vector similarity search.
    /// </summary>
    /// <param name="query">The query string to search for.</param>
    /// <returns>List of relevant memory strings.</returns>
    Task<List<string>> RetrieveRelevantMemoriesAsync(string query);

    /// <summary>
    /// Updates character state in persistent storage.
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <param name="state">The state object to store.</param>
    Task UpdateCharacterStateAsync(string characterId, object state);

    /// <summary>
    /// Retrieves character state from persistent storage.
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <returns>The character state object.</returns>
    Task<object> GetCharacterStateAsync(string characterId);
}

