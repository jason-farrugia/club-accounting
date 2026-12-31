using System.Text;
using ClubAccounting.Application.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClubAccounting.Api.Authentication;

public class JwtBearerSetup(IOptions<JwtSettings> jwtSettings) : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name == JwtBearerDefaults.AuthenticationScheme)
        {
            Configure(options);
        }
    }

    public void Configure(JwtBearerOptions options)
    {
        options.MapInboundClaims = false;
        options.Events = new JwtBearerEvents { OnTokenValidated = RejectInactiveUserAsync };
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = JwtSettings.Issuer,
            ValidAudience = JwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Value.SigningKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuerSigningKey = true,
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = JwtRegisteredClaimNames.UniqueName,
        };
    }

    /// <summary>Checked on each request, so a deactivation takes effect before the token expires.</summary>
    private static async Task RejectInactiveUserAsync(TokenValidatedContext context)
    {
        var isUserActive = context.HttpContext.RequestServices.GetRequiredService<IsUserActiveHandler>();

        if (context.Principal?.GetUserId() is not { } userId
            || !await isUserActive.HandleAsync(userId, context.HttpContext.RequestAborted))
        {
            context.Fail("The user is not active.");
        }
    }
}
