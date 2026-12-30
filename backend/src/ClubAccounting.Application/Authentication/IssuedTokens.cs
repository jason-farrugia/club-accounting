using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public sealed record IssuedTokens(LoginResult Result, RefreshToken Storage);
