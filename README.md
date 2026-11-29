# Shakespearean Custom Engine Agent

The .NET 10 Microsoft 365 Agents SDK host in [AgentHost](./AgentHost) receives messages at `/api/messages` and sends them to the Agent Framework chatbot. The weather sub-agent returns fixed sample weather, not live conditions. The time tool returns UTC. The light tools control a compatible Busylight attached to the Windows machine running the host, not the user's Copilot client. The calculator class is included but isn't registered as an agent tool.

## Build and test locally

Use the Azure CLI account that already has access to the Foundry model deployment. The endpoint and deployment use standard ASP.NET Core configuration (`Foundry:Endpoint` and `Foundry:DeploymentName`); no API key is needed. The default deployment name is `gpt-5.4-mini`.

From the project folder in PowerShell 7.4 or newer, run:

```powershell
.\Start-Playground.ps1
```

The script builds and starts the agent host, waits for it to respond, and starts Agents Playground in the same terminal. Open <http://127.0.0.1:56150> or use the port printed by Playground if the default is busy. Press `Ctrl+C` to stop both.

The launcher needs Windows, the .NET 10 SDK, and Node.js with `npx`. It uses `Foundry__Endpoint` when set, otherwise it reuses the `endpoint_gpt-5.4-mini` user environment variable from the original console app. Run `az login` if you aren't already signed in with an account that can access the deployment. No tunnel, provisioning, or publishing is needed.

Tell the agent to remember a phrase, then ask for it in the same chat and in a new conversation. Only the original conversation for that user should remember it. Try asking for the current UTC time and for sample weather in a city. Sessions are held in memory per channel, tenant, conversation, and sender; they reset when the host restarts and are not shared across instances.

## Before deploying to Copilot

The existing Toolkit package and icons are retained. The app manifest now expects `BOT_ID` (the registered bot's client ID) in addition to the existing Toolkit app settings. Before packaging for real use, supply the bot ID and replace the generated developer URLs with your own. The Playground profile is loopback-only and uses anonymous inbound activities. Outside Development, the host requires SDK authentication (configure `TokenValidation`, `Connections`, and `ConnectionsMap`) and uses the host's system-assigned managed identity for Foundry. No cloud setup is needed for the local test.

## Report an issue

Select Visual Studio > Help > Send Feedback > Report a Problem. 
Or, create an issue directly in our GitHub repository:
https://github.com/OfficeDev/TeamsFx/issues
