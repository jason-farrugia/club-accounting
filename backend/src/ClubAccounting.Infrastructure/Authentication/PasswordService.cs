using System.Security.Cryptography;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ClubAccounting.Infrastructure.Authentication;

internal sealed class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> hasher = new();
    private readonly User dummy = new() { Username = string.Empty, PasswordHash = string.Empty };

    public PasswordService()
    {
        dummy.PasswordHash = Hash(dummy, Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
    }

    public string Hash(User user, string password) => hasher.HashPassword(user, password);

    public bool Verify(User? user, string password)
    {
        var candidate = user ?? dummy;
        var result = hasher.VerifyHashedPassword(candidate, candidate.PasswordHash, password);
        return user is not null && result != PasswordVerificationResult.Failed;
    }
}
