namespace ClubAccounting.Application.Authentication;

/// <summary>A freshly issued refresh token. Only <see cref="Hash"/> may be stored.</summary>
public record NewRefreshToken(string Value, string Hash, DateTime ExpiresAt);
