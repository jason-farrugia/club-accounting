namespace ClubAccounting.Application.Authentication;

public record SignedInUser(string Username, IReadOnlyList<string> Roles);
