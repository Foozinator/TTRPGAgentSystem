namespace TTRPGAgentSystem.Infrastructure.VectorDb;

/// <summary>
/// Search result from vector database query.
/// </summary>
public class SearchResult
{
    /// <summary>
    /// The text content of the result.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Similarity score (0.0 to 1.0).
    /// </summary>
    public double Score { get; set; }

    /// <summary>
    /// Additional metadata associated with the result.
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Interface for vector database client for storing and retrieving embeddings.
/// </summary>
public interface IVectorDbClient
{
    /// <summary>
    /// Stores an embedding with associated metadata.
    /// </summary>
    /// <param name="text">The text to store.</param>
    /// <param name="metadata">Additional metadata to associate with the text.</param>
    Task StoreEmbeddingAsync(string text, Dictionary<string, object> metadata);

    /// <summary>
    /// Searches for similar texts using vector similarity.
    /// </summary>
    /// <param name="query">The query text.</param>
    /// <param name="topK">Number of results to return.</param>
    /// <returns>List of search results ordered by similarity.</returns>
    Task<List<SearchResult>> SearchAsync(string query, int topK = 5);
}

