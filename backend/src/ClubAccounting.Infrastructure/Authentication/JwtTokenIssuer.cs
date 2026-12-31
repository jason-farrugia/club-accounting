using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClubAccounting.Infrastructure.Authentication;

public class JwtTokenIssuer(IOptions<JwtSettings> options, TimeProvider timeProvider) : ITokenIssuer
{
    private const int RefreshTokenBytes = 32;

    public AccessToken IssueAccessToken(User user)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtSettings.Issuer,
            Audience = JwtSettings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now + settings.AccessTokenLifetime,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            ]),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        });

        return new AccessToken(token, (int)settings.AccessTokenLifetime.TotalSeconds);
    }

    public NewRefreshToken IssueRefreshToken()
    {
        var value = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(RefreshTokenBytes));
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
        var expiresAt = timeProvider.GetUtcNow().UtcDateTime + options.Value.RefreshTokenLifetime;

        return new NewRefreshToken(value, hash, expiresAt);
    }
}
