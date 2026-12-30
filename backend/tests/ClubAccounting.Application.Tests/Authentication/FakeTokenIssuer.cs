using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Authentication;

internal sealed class FakeTokenIssuer : ITokenIssuer
{
    public static readonly DateTime ExpiresAt = new(2030, 1, 8, 0, 0, 0, DateTimeKind.Utc);

    public AccessToken IssueAccessToken(User user)
    {
        return new AccessToken("access", 900);
    }

    public NewRefreshToken IssueRefreshToken()
    {
        return new NewRefreshToken("refresh", "refresh-hash", ExpiresAt);
    }
}
