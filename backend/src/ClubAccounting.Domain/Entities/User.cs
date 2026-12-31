using Ardalis.GuardClauses;
using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

public class User : AuditableEntity
{
    public const int UsernameMaxLength = 256;
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 256;
    public const string AdministratorUsername = "admin";

    public User(string username, string passwordHash)
    {
        Username = Guard.Against.NullOrWhiteSpace(username);
        NormalizedUsername = Normalize(username);
        PasswordHash = Guard.Against.NullOrWhiteSpace(passwordHash);
        IsActive = true;
    }

    private User()
    {
    }

    public string Username { get; private set; } = null!;

    public string NormalizedUsername { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    /// <summary>Not set for a user stored before names existed, until the user is next saved.</summary>
    public string? FirstName { get; private set; }

    public string? NormalizedFirstName { get; private set; }

    public string? LastName { get; private set; }

    public string? NormalizedLastName { get; private set; }

    public string? Email { get; private set; }

    public string? NormalizedEmail { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsAdministratorAccount => NormalizedUsername == Normalize(AdministratorUsername);

    /// <summary>The form used for uniqueness, search, sorting and lookups, so letter case is ignored.</summary>
    public static string Normalize(string value)
    {
        Guard.Against.Null(value);

        return value.ToUpperInvariant();
    }

    public void SetUsername(string username)
    {
        Username = Guard.Against.NullOrWhiteSpace(username).Trim();
        NormalizedUsername = Normalize(Username);
    }

    public void SetName(string firstName, string lastName)
    {
        FirstName = Guard.Against.NullOrWhiteSpace(firstName).Trim();
        NormalizedFirstName = Normalize(FirstName);
        LastName = Guard.Against.NullOrWhiteSpace(lastName).Trim();
        NormalizedLastName = Normalize(LastName);
    }

    public void SetEmail(string email)
    {
        Email = Guard.Against.NullOrWhiteSpace(email).Trim();
        NormalizedEmail = Normalize(Email);
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = Guard.Against.NullOrWhiteSpace(passwordHash);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reactivate()
    {
        IsActive = true;
    }
}
