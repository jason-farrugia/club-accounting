namespace ClubAccounting.Api.Authentication;

public sealed record LoginResponse(string AccessToken, string RefreshToken, int ExpiresIn);
