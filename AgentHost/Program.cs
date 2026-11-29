using CustomEngineAgent;
using Microsoft.Agents.Hosting.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(FoundryChat.Create(builder.Configuration, builder.Environment));
builder.AddAgentDefaults()
    .AddAgent<ChatAgent>()
    .AddAgentAuthorization(BotServiceAuthentication.Configure);

var app = builder.Build();
app.UseAgents();
app.MapDefaultAgentEndpoints();
app.Run();
