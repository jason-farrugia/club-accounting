using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

public sealed class RefreshToken : BaseEntity
{
    public required long UserId { get; init; }
    public required byte[] TokenHash { get; init; }
    public required DateTime ExpiresAt { get; init; }
}
