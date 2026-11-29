# Shakespearean Custom Engine Agent

The .NET 10 Microsoft 365 Agents SDK host in [AgentHost](./AgentHost) receives messages at `/api/messages` and sends them to the Agent Framework chatbot. The weather sub-agent returns fixed sample weather, not live conditions. The time tool returns UTC. Busylight hardware is not required.

## Build and test locally

Use the Azure CLI account that already has access to the Foundry model deployment. The endpoint and deployment use standard ASP.NET Core configuration (`Foundry:Endpoint` and `Foundry:DeploymentName`); no API key is needed. The default deployment name is `gpt-5.4-mini`.

In PowerShell, reuse the endpoint configured for the original console app, or set `Foundry__Endpoint` to your existing deployment endpoint:

```powershell
az login
$env:Foundry__Endpoint = [Environment]::GetEnvironmentVariable('endpoint_gpt-5.4-mini', 'User')
dotnet build .\AgentHost\AgentHost.csproj
dotnet run --project .\AgentHost\AgentHost.csproj --launch-profile Playground
```

In a second terminal, start Agents Playground without a tunnel or provisioning:

```powershell
npx --yes --package @microsoft/m365agentsplayground@0.2.30 agentsplayground -e http://localhost:3978/api/messages -c msteams --disable-telemetry
```

Tell the agent to remember a phrase, then ask for it in the same chat and in a new conversation. Only the original conversation for that user should remember it. Try asking for the current UTC time and for sample weather in a city. Sessions are held in memory per channel, tenant, conversation, and sender; they reset when the host restarts and are not shared across instances.

## Before deploying to Copilot

The existing Toolkit package and icons are retained. The app manifest now expects `BOT_ID` (the registered bot's client ID) in addition to the existing Toolkit app settings. Before packaging for real use, supply the bot ID and replace the generated developer URLs with your own. The Playground profile is loopback-only and uses anonymous inbound activities. Outside Development, the host requires SDK authentication (configure `TokenValidation`, `Connections`, and `ConnectionsMap`) and uses the host's system-assigned managed identity for Foundry. No cloud setup is needed for the local test.

## Report an issue

Select Visual Studio > Help > Send Feedback > Report a Problem. 
Or, create an issue directly in our GitHub repository:
https://github.com/OfficeDev/TeamsFx/issues
