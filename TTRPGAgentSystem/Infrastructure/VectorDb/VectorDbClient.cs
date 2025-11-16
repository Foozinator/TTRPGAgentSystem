using Microsoft.Extensions.Logging;

namespace TTRPGAgentSystem.Infrastructure.VectorDb;

/// <summary>
/// Stubbed vector database client implementation for MVP.
/// Returns empty results (no retrieval yet).
/// </summary>
public class VectorDbClient : IVectorDbClient
{
    private readonly ILogger<VectorDbClient> _logger;

    /// <summary>
    /// Initializes a new instance of the VectorDbClient class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public VectorDbClient(ILogger<VectorDbClient> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Stores an embedding with associated metadata.
    /// MVP: Stubbed (no actual storage).
    /// </summary>
    /// <param name="text">The text to store.</param>
    /// <param name="metadata">Additional metadata to associate with the text.</param>
    public Task StoreEmbeddingAsync(string text, Dictionary<string, object> metadata)
    {
        // MVP: Stubbed - no actual storage
        _logger.LogDebug("Storing embedding (stubbed for MVP): {TextLength} chars", text.Length);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Searches for similar texts using vector similarity.
    /// MVP: Returns empty results (no retrieval yet).
    /// </summary>
    /// <param name="query">The query text.</param>
    /// <param name="topK">Number of results to return.</param>
    /// <returns>Empty list (stubbed for MVP).</returns>
    public Task<List<SearchResult>> SearchAsync(string query, int topK = 5)
    {
        // MVP: Return empty list - no retrieval yet
        _logger.LogDebug("Searching vector DB (stubbed for MVP): {Query}", query);
        return Task.FromResult(new List<SearchResult>());
    }
}

