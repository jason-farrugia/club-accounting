namespace ClubAccounting.Application.Authentication;

public record SignedInUser(long Id, string Username, IReadOnlyList<string> Roles);
