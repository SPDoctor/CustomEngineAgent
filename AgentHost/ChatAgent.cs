using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder.State;
using Microsoft.Agents.Core.Models;

namespace CustomEngineAgent;

[Agent(name: "CustomEngineAgent", description: "A Shakespearean assistant with time and sample weather tools", version: "1.0")]
public sealed class ChatAgent(AgentApplicationOptions options, FoundryChat chat, ILogger<ChatAgent> logger)
    : AgentApplication(options)
{
    [MessageRoute]
    private async Task OnMessageAsync(ITurnContext turnContext, ITurnState turnState, CancellationToken cancellationToken)
    {
        var activity = turnContext.Activity;
        var text = activity.Text?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            await turnContext.SendActivityAsync("Please send a text message.", cancellationToken: cancellationToken);
            return;
        }

        var channel = activity.ChannelId?.ToString();
        var conversationId = activity.Conversation?.Id;
        var userId = activity.From?.Id;
        if (string.IsNullOrWhiteSpace(channel) || string.IsNullOrWhiteSpace(conversationId) || string.IsNullOrWhiteSpace(userId))
        {
            logger.LogWarning("Cannot start a chat turn without a channel, conversation ID, and sender ID.");
            await turnContext.SendActivityAsync("I couldn't identify this conversation or sender.", cancellationToken: cancellationToken);
            return;
        }

        var key = new ChatSessionKey(channel, activity.Conversation?.TenantId, conversationId, userId);
        var reply = await chat.ReplyAsync(key, text, cancellationToken);
        await turnContext.SendActivityAsync(MessageFactory.Text(reply), cancellationToken);
    }
}
