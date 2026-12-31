using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Departments;

public class GetDepartmentHandler(IDepartmentRepository departments, DepartmentAccess access)
{
    /// <returns>The department, or <see langword="null"/> when it does not exist or the user may not see it.</returns>
    public async Task<Department?> HandleAsync(long userId, long id, CancellationToken cancellationToken)
    {
        var scope = await access.GetScopeAsync(userId, cancellationToken);

        return scope.Includes(id) ? await departments.FindByIdAsync(id, cancellationToken) : null;
    }
}
