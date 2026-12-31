using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ClubAccounting.Infrastructure.Authentication;

public class PasswordHasherAdapter : IPasswordHasher
{
    // PasswordHasher<TUser> takes a user but does not read it.
    private readonly PasswordHasher<User> _passwordHasher = new();

    public PasswordHasherAdapter()
    {
        DummyHash = Hash(Guid.NewGuid().ToString());
    }

    public string DummyHash { get; }

    public string Hash(string password)
    {
        return _passwordHasher.HashPassword(null!, password);
    }

    public bool Verify(string passwordHash, string password)
    {
        return _passwordHasher.VerifyHashedPassword(null!, passwordHash, password) != PasswordVerificationResult.Failed;
    }
}
