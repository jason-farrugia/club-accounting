namespace ClubAccounting.Api.Authentication;

public record LoginResponse(string AccessToken, string RefreshToken, int ExpiresIn);
