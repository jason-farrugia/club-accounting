namespace ClubAccounting.Api.Authentication;

public record CurrentUserResponse(string Username, IReadOnlyList<string> Roles);
