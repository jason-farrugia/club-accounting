namespace ClubAccounting.Application.Authentication;

public interface IPasswordHasher
{
    /// <summary>A hash of no user's password, verified when a username is unknown so both failures take as long.</summary>
    string DummyHash { get; }

    string Hash(string password);

    bool Verify(string passwordHash, string password);
}
