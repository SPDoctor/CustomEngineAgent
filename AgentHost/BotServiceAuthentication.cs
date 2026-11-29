using Microsoft.Agents.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace CustomEngineAgent;

internal static class BotServiceAuthentication
{
    public static void Configure(IHostApplicationBuilder builder)
    {
        var audiences = builder.Configuration.GetSection("TokenValidation:Audiences").Get<string[]>();
        if (audiences is null || audiences.Length == 0 || audiences.Any(id => !Guid.TryParse(id, out _)))
        {
            throw new InvalidOperationException("Set TokenValidation:Audiences to the registered bot client ID.");
        }

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MetadataAddress = AuthenticationConstants.PublicAzureBotServiceOpenIdMetadataUrl;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = AuthenticationConstants.BotFrameworkTokenIssuer,
                ValidAudiences = audiences,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true
            };
        });
    }
}
