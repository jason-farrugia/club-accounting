using Ardalis.GuardClauses;
using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

public class UserDepartment : AuditableEntity
{
    public UserDepartment(long userId, long departmentId)
    {
        UserId = Guard.Against.NegativeOrZero(userId);
        DepartmentId = Guard.Against.NegativeOrZero(departmentId);
    }

    private UserDepartment()
    {
    }

    public long UserId { get; private set; }

    public long DepartmentId { get; private set; }
}
