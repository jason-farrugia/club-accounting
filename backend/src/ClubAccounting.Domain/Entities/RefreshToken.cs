using Ardalis.GuardClauses;
using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

public class RefreshToken : AuditableEntity
{
    public RefreshToken(long userId, string tokenHash, DateTime expiresAt)
    {
        UserId = Guard.Against.NegativeOrZero(userId);
        TokenHash = Guard.Against.NullOrWhiteSpace(tokenHash);
        ExpiresAt = expiresAt;
    }

    private RefreshToken()
    {
    }

    public long UserId { get; private set; }

    public string TokenHash { get; private set; } = null!;

    public DateTime ExpiresAt { get; private set; }
}
