using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Scene manager implementation that detects scene transitions by analyzing narrative messages.
/// Detects location keywords in system and narrative messages to identify scene boundaries.
/// </summary>
public class SceneManager : ISceneManager
{
    private readonly ILogger<SceneManager> _logger;
    private Scene _currentScene;

    /// <summary>
    /// Initializes a new instance of the SceneManager class.
    /// </summary>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public SceneManager(ILogger<SceneManager> logger)
    {
        _logger = logger;
        _currentScene = new Scene
        {
            SceneId = "default",
            Name = "Starting Scene",
            Description = "The beginning of the adventure.",
            StartTime = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Gets the current scene.
    /// </summary>
    public Scene CurrentScene => _currentScene;

    /// <summary>
    /// Event fired when a scene transition occurs.
    /// </summary>
    public event EventHandler<SceneTransitionEventArgs>? OnSceneTransition;

    /// <summary>
    /// Processes a message to detect scene boundary markers and trigger transitions.
    /// </summary>
    /// <param name="message">The message to process.</param>
    public Task ProcessMessageAsync(Message message)
    {
        // Look for scene transition indicators in system messages or narrative content
        if (message.Type == MessageType.System && message.Content.Contains("Scene:", StringComparison.OrdinalIgnoreCase))
        {
            var sceneName = ExtractSceneName(message.Content);
            if (!string.IsNullOrEmpty(sceneName) && sceneName != _currentScene.Name)
            {
                TransitionToNewScene(sceneName, message);
            }
        }
        // Also check for location keywords in speech/action messages
        else if (message.Type == MessageType.Speech || message.Type == MessageType.Action)
        {
            var locationKeywords = new[] { "arrive", "enter", "travel to", "reach", "leave", "exit" };
            var lowerContent = message.Content.ToLowerInvariant();
            
            foreach (var keyword in locationKeywords)
            {
                if (lowerContent.Contains(keyword))
                {
                    // Try to extract location name (simple heuristic)
                    var potentialLocation = ExtractLocationFromContent(message.Content);
                    if (!string.IsNullOrEmpty(potentialLocation) && potentialLocation != _currentScene.Name)
                    {
                        TransitionToNewScene(potentialLocation, message);
                        break;
                    }
                }
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Transitions to a new scene and fires the transition event.
    /// </summary>
    /// <param name="sceneName">The name of the new scene.</param>
    /// <param name="triggerMessage">The message that triggered the transition.</param>
    private void TransitionToNewScene(string sceneName, Message triggerMessage)
    {
        var previousScene = _currentScene;
        _currentScene = new Scene
        {
            SceneId = Guid.NewGuid().ToString(),
            Name = sceneName,
            Description = $"Scene: {sceneName}",
            StartTime = DateTime.UtcNow
        };

        _logger.LogInformation("Scene transition: {PreviousScene} -> {NewScene}", previousScene.Name, sceneName);

        OnSceneTransition?.Invoke(this, new SceneTransitionEventArgs
        {
            PreviousScene = previousScene,
            NewScene = _currentScene,
            TriggerMessage = triggerMessage
        });
    }

    /// <summary>
    /// Extracts scene name from a system message content.
    /// </summary>
    /// <param name="content">The message content.</param>
    /// <returns>The extracted scene name, or empty string if not found.</returns>
    private string ExtractSceneName(string content)
    {
        // Look for "Scene: <name>" pattern
        var sceneIndex = content.IndexOf("Scene:", StringComparison.OrdinalIgnoreCase);
        if (sceneIndex >= 0)
        {
            var start = sceneIndex + "Scene:".Length;
            var sceneName = content.Substring(start).Trim();
            // Take first line or first 50 characters
            var newlineIndex = sceneName.IndexOf('\n');
            if (newlineIndex > 0)
            {
                sceneName = sceneName.Substring(0, newlineIndex);
            }
            return sceneName.Trim();
        }
        return string.Empty;
    }

    /// <summary>
    /// Attempts to extract a location name from message content.
    /// </summary>
    /// <param name="content">The message content.</param>
    /// <returns>The extracted location name, or empty string if not found.</returns>
    private string ExtractLocationFromContent(string content)
    {
        // Simple heuristic: look for capitalized words after location keywords
        // This is a basic implementation; could be enhanced with NLP
        var words = content.Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
        var locationKeywords = new[] { "arrive", "enter", "travel", "reach", "leave", "exit", "at", "in", "to" };
        
        for (int i = 0; i < words.Length - 1; i++)
        {
            var word = words[i].ToLowerInvariant();
            if (locationKeywords.Contains(word) && i + 1 < words.Length)
            {
                var nextWord = words[i + 1];
                // If next word is capitalized, it might be a location
                if (char.IsUpper(nextWord[0]) && nextWord.Length > 2)
                {
                    return nextWord;
                }
            }
        }
        
        return string.Empty;
    }
}

