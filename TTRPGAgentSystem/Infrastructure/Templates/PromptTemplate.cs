using System.Linq;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Services;

namespace TTRPGAgentSystem.Infrastructure.Templates;

/// <summary>
/// Prompt template implementation for building LLM prompts.
/// </summary>
public class PromptTemplate : IPromptTemplate
{
    /// <summary>
    /// Builds the system prompt with character information and guardrails.
    /// </summary>
    /// <param name="character">The character sheet.</param>
    /// <param name="guardrails">List of guardrail rules.</param>
    /// <returns>The formatted system prompt.</returns>
    public string BuildSystemPrompt(CharacterSheet character, List<string> guardrails)
    {
        var prompt = $@"You are {character.Name}, a character in a tabletop role-playing game.

CHARACTER INFORMATION:
{character.Description}

PERSONALITY:
{character.Personality}

BACKSTORY:
{character.Backstory}";

        if (guardrails.Count > 0)
        {
            prompt += "\n\nGUARDRAILS (CRITICAL - FOLLOW THESE RULES):";
            for (int i = 0; i < guardrails.Count; i++)
            {
                prompt += $"\n{i + 1}. {guardrails[i]}";
            }
        }

        prompt += "\n\nRespond naturally as your character would. Use quotes for speech and describe actions clearly.";

        return prompt;
    }

    /// <summary>
    /// Builds the user prompt with scene history and current message.
    /// </summary>
    /// <param name="sceneHistory">Recent conversation history.</param>
    /// <param name="currentMessage">The current message to respond to.</param>
    /// <param name="memories">Optional retrieved memories from past scenes.</param>
    /// <returns>The formatted user prompt.</returns>
    public string BuildUserPrompt(List<Message> sceneHistory, Message currentMessage, List<string>? memories = null)
    {
        var prompt = "RECENT CONVERSATION:\n";

        if (sceneHistory.Count > 0)
        {
            foreach (var msg in sceneHistory.TakeLast(20)) // Last 20 messages
            {
                prompt += $"[{msg.SenderId}]: {msg.Content}\n";
            }
        }
        else
        {
            prompt += "(No previous conversation)\n";
        }

        if (memories != null && memories.Count > 0)
        {
            prompt += "\nRELEVANT MEMORIES FROM PAST SCENES:\n";
            foreach (var memory in memories)
            {
                prompt += $"- {memory}\n";
            }
        }

        prompt += $"\nCURRENT MESSAGE TO RESPOND TO:\n[{currentMessage.SenderId}]: {currentMessage.Content}\n";
        prompt += "\nHow does your character respond?";

        return prompt;
    }
}

