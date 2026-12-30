using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public interface ITokenIssuer
{
    AccessToken IssueAccessToken(User user);

    NewRefreshToken IssueRefreshToken();
}
