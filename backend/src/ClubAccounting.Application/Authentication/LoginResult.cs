namespace ClubAccounting.Application.Authentication;

public record LoginResult(string AccessToken, string RefreshToken, int ExpiresInSeconds);
