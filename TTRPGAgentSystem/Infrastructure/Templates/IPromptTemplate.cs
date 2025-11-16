using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Services;

namespace TTRPGAgentSystem.Infrastructure.Templates;

/// <summary>
/// Interface for building prompts for LLM interactions.
/// </summary>
public interface IPromptTemplate
{
    /// <summary>
    /// Builds the system prompt with character information and guardrails.
    /// </summary>
    /// <param name="character">The character sheet.</param>
    /// <param name="guardrails">List of guardrail rules.</param>
    /// <returns>The formatted system prompt.</returns>
    string BuildSystemPrompt(CharacterSheet character, List<string> guardrails);

    /// <summary>
    /// Builds the user prompt with scene history and current message.
    /// </summary>
    /// <param name="sceneHistory">Recent conversation history.</param>
    /// <param name="currentMessage">The current message to respond to.</param>
    /// <param name="memories">Optional retrieved memories from past scenes.</param>
    /// <returns>The formatted user prompt.</returns>
    string BuildUserPrompt(List<Message> sceneHistory, Message currentMessage, List<string>? memories = null);
}

