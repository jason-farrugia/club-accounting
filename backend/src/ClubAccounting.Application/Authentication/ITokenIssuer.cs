using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public interface ITokenIssuer
{
    IssuedTokens Issue(User user);
}
