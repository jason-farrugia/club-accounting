namespace ClubAccounting.Api.Authentication;

public record CurrentUserResponse(long Id, string Username, IReadOnlyList<string> Roles);
