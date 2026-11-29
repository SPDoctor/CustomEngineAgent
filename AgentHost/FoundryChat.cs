using System.Collections.Concurrent;
using Azure.AI.Projects;
using Azure.Core;
using Azure.Identity;
using CustomEngineAgent.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace CustomEngineAgent;

public readonly record struct ChatSessionKey(string Channel, string? TenantId, string ConversationId, string UserId);

public sealed class FoundryChat(AIAgent agent)
{
    private readonly ConcurrentDictionary<ChatSessionKey, SessionSlot> sessions = new();

    public static FoundryChat Create(IConfiguration configuration, IHostEnvironment environment)
    {
        if (!Uri.TryCreate(configuration["Foundry:Endpoint"], UriKind.Absolute, out var endpoint) ||
            endpoint.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException("Set Foundry:Endpoint to the HTTPS endpoint used by your existing Foundry deployment.");
        }

        var deployment = configuration["Foundry:DeploymentName"];
        if (string.IsNullOrWhiteSpace(deployment))
        {
            throw new InvalidOperationException("Set Foundry:DeploymentName to your existing model deployment name.");
        }

        // The console app accepts an OpenAI v1 URL, but AIProjectClient expects its base URL.
        const string openAiSuffix = "/openai/v1";
        var path = endpoint.AbsolutePath.TrimEnd('/');
        if (path.EndsWith(openAiSuffix, StringComparison.OrdinalIgnoreCase))
        {
            endpoint = new UriBuilder(endpoint) { Path = path[..^openAiSuffix.Length] + "/" }.Uri;
        }

        TokenCredential credential = environment.IsDevelopment()
            ? new AzureCliCredential()
            : new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
        var client = new AIProjectClient(endpoint, credential);

        var weatherAgent = client.AsAIAgent(
            model: deployment,
            name: "WeatherAgent",
            instructions: "You are a helpful agent giving weather information. Clearly identify the tool's weather as sample data, not a live forecast.",
            tools: [AIFunctionFactory.Create(WeatherPlugin.GetWeather)]);

        var agent = client.AsAIAgent(
            model: deployment,
            instructions: "You are a helpful assistant who responds to the user in the style of William Shakespeare.",
            tools: [
                weatherAgent.AsAIFunction(),
                AIFunctionFactory.Create(LightPlugin.LightOn),
                AIFunctionFactory.Create(LightPlugin.LightOff),
                AIFunctionFactory.Create(LightPlugin.LightFlash),
                AIFunctionFactory.Create(TimePlugin.Time)
            ]);

        return new FoundryChat(agent);
    }

    public async Task<string> ReplyAsync(ChatSessionKey key, string text, CancellationToken cancellationToken)
    {
        var slot = sessions.GetOrAdd(key, static _ => new SessionSlot());
        await slot.Gate.WaitAsync(cancellationToken);
        try
        {
            slot.Session ??= await agent.CreateSessionAsync(cancellationToken);
            var response = await agent.RunAsync(text, slot.Session, cancellationToken: cancellationToken);
            return string.IsNullOrWhiteSpace(response.Text)
                ? "I received no text from the model. Please try again."
                : response.Text;
        }
        finally
        {
            slot.Gate.Release();
        }
    }

    private sealed class SessionSlot
    {
        public readonly SemaphoreSlim Gate = new(1, 1);
        public AgentSession? Session { get; set; }
    }
}
