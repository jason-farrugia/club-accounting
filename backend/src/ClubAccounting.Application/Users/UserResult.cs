namespace ClubAccounting.Application.Users;

/// <summary>The outcome of creating or updating a user.</summary>
public record UserResult(
    UserStatus Status,
    UserDetails? User = null,
    IReadOnlyDictionary<string, string[]>? Errors = null);
