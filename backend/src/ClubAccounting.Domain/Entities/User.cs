using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

public sealed class User : AuditableEntity
{
    public required string Username { get; init; }
    public required string PasswordHash { get; set; }
}
