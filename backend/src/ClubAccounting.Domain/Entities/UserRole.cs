using Ardalis.GuardClauses;
using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

public class UserRole : AuditableEntity
{
    public UserRole(long userId, long roleId)
    {
        UserId = Guard.Against.NegativeOrZero(userId);
        RoleId = Guard.Against.NegativeOrZero(roleId);
    }

    private UserRole()
    {
    }

    public long UserId { get; private set; }

    public long RoleId { get; private set; }
}
