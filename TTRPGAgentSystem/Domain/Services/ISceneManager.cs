using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Services;

/// <summary>
/// Scene data model containing location and context information.
/// </summary>
public class Scene
{
    /// <summary>
    /// Scene identifier.
    /// </summary>
    public string SceneId { get; set; } = string.Empty;

    /// <summary>
    /// Scene name/location.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Scene description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// When the scene started.
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Additional scene metadata.
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Event arguments for scene transition events.
/// </summary>
public class SceneTransitionEventArgs : EventArgs
{
    /// <summary>
    /// The previous scene.
    /// </summary>
    public Scene? PreviousScene { get; set; }

    /// <summary>
    /// The new scene.
    /// </summary>
    public Scene NewScene { get; set; } = null!;

    /// <summary>
    /// The message that triggered the transition.
    /// </summary>
    public Message TriggerMessage { get; set; } = null!;
}

/// <summary>
/// Interface for managing scene transitions and current scene state.
/// </summary>
public interface ISceneManager
{
    /// <summary>
    /// Gets the current scene.
    /// </summary>
    Scene CurrentScene { get; }

    /// <summary>
    /// Event fired when a scene transition occurs.
    /// </summary>
    event EventHandler<SceneTransitionEventArgs>? OnSceneTransition;

    /// <summary>
    /// Processes a message to detect scene boundary markers and trigger transitions.
    /// </summary>
    /// <param name="message">The message to process.</param>
    Task ProcessMessageAsync(Message message);
}

