using ClubAccounting.Application.Roles;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Departments;

/// <summary>Answers which departments a user may access, from the roles and assignments stored now.</summary>
public class DepartmentAccess(IRoleRepository roles, IDepartmentRepository departments)
{
    public async Task<DepartmentScope> GetScopeAsync(long userId, CancellationToken cancellationToken)
    {
        var held = await roles.GetCodesForUserAsync(userId, cancellationToken);

        if (held.Contains(Role.AdministratorCode, StringComparer.OrdinalIgnoreCase))
        {
            return DepartmentScope.All;
        }

        if (!held.Contains(Role.DepartmentAccountantCode, StringComparer.OrdinalIgnoreCase))
        {
            return DepartmentScope.None;
        }

        var assigned = await departments.GetIdsForUsersAsync([userId], cancellationToken);

        return DepartmentScope.Only([.. assigned[userId]]);
    }
}
