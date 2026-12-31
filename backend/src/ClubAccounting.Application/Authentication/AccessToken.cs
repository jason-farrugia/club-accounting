namespace ClubAccounting.Application.Authentication;

public record AccessToken(string Value, int ExpiresInSeconds);
