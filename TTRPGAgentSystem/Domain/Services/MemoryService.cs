using System.Linq;
using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Memory service implementation for MVP.
/// For MVP, compression returns simple concatenated summary without LLM call.
/// Vector DB operations are stubbed (no retrieval yet).
/// </summary>
public class MemoryService : IMemoryService
{
    private readonly ILogger<MemoryService> _logger;

    /// <summary>
    /// Initializes a new instance of the MemoryService class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public MemoryService(ILogger<MemoryService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Compresses a conversation transcript into a summary using LLM.
    /// MVP: Returns simple concatenated summary without LLM call.
    /// </summary>
    /// <param name="transcript">List of messages to compress.</param>
    /// <returns>Compressed summary text.</returns>
    public Task<string> CompressContextAsync(List<Message> transcript)
    {
        if (transcript == null || transcript.Count == 0)
        {
            return Task.FromResult(string.Empty);
        }

        // MVP: Simple concatenation of non-placeholder messages
        // TODO: Implement LLM-based compression
        var summary = string.Join("\n", transcript
            .Where(m => m.Type != MessageType.Placeholder)
            .Select(m => $"[{m.SenderId}]: {m.Content}"));

        _logger.LogDebug("Compressed {Count} messages into summary", transcript.Count);
        return Task.FromResult(summary);
    }

    /// <summary>
    /// Stores a scene summary in the vector database for later retrieval.
    /// MVP: Stubbed (no actual storage).
    /// </summary>
    /// <param name="summary">The summary text to store.</param>
    /// <param name="metadata">Additional metadata to associate with the summary.</param>
    public Task StoreSceneSummaryAsync(string summary, Dictionary<string, object> metadata)
    {
        // MVP: Stubbed - no actual storage
        _logger.LogDebug("Storing scene summary (stubbed for MVP)");
        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieves relevant memories from past scenes using vector similarity search.
    /// MVP: Returns empty list (no retrieval yet).
    /// </summary>
    /// <param name="query">The query string to search for.</param>
    /// <returns>List of relevant memory strings.</returns>
    public Task<List<string>> RetrieveRelevantMemoriesAsync(string query)
    {
        // MVP: Return empty list - no retrieval yet
        _logger.LogDebug("Retrieving memories for query: {Query} (stubbed for MVP)", query);
        return Task.FromResult(new List<string>());
    }

    /// <summary>
    /// Updates character state in persistent storage.
    /// MVP: Stubbed (no actual storage).
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <param name="state">The state object to store.</param>
    public Task UpdateCharacterStateAsync(string characterId, object state)
    {
        // MVP: Stubbed - no actual storage
        _logger.LogDebug("Updating character state for {CharacterId} (stubbed for MVP)", characterId);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieves character state from persistent storage.
    /// MVP: Returns empty object (no retrieval yet).
    /// </summary>
    /// <param name="characterId">The character ID.</param>
    /// <returns>The character state object.</returns>
    public Task<object> GetCharacterStateAsync(string characterId)
    {
        // MVP: Return empty object - no retrieval yet
        _logger.LogDebug("Retrieving character state for {CharacterId} (stubbed for MVP)", characterId);
        return Task.FromResult<object>(new Dictionary<string, object>());
    }
}

