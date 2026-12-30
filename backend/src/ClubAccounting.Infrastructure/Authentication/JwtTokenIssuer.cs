using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClubAccounting.Infrastructure.Authentication;

internal sealed class JwtTokenIssuer(TokenSettings settings) : ITokenIssuer
{
    private static readonly TimeSpan AccessLifetime = TimeSpan.FromMinutes(15);
    private readonly SigningCredentials credentials = new(new SymmetricSecurityKey(settings.SigningKey),
        SecurityAlgorithms.HmacSha256);

    public IssuedTokens Issue(User user)
    {
        var now = DateTime.UtcNow;
        var access = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = TokenSettings.Issuer,
            Audience = TokenSettings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(AccessLifetime),
            SigningCredentials = credentials,
            Claims = new Dictionary<string, object>
            {
                ["sub"] = user.Id.ToString(CultureInfo.InvariantCulture),
                ["name"] = user.Username
            }
        });
        var refresh = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));
        return new IssuedTokens(new LoginResult(access, refresh, (int)AccessLifetime.TotalSeconds),
            new RefreshToken
            {
                UserId = user.Id,
                TokenHash = SHA256.HashData(Encoding.UTF8.GetBytes(refresh)),
                ExpiresAt = now.AddDays(30)
            });
    }
}
