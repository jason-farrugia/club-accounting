using Ardalis.GuardClauses;
using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

public class User : AuditableEntity
{
    public User(string username, string passwordHash)
    {
        Username = Guard.Against.NullOrWhiteSpace(username);
        NormalizedUsername = Normalize(username);
        PasswordHash = Guard.Against.NullOrWhiteSpace(passwordHash);
    }

    private User()
    {
    }

    public string Username { get; private set; } = null!;

    public string NormalizedUsername { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    /// <summary>The form of a username that is unique and used for lookups, so letter case is ignored.</summary>
    public static string Normalize(string username)
    {
        Guard.Against.Null(username);

        return username.ToUpperInvariant();
    }
}
