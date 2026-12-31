using ClubAccounting.Application.Departments;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

/// <summary>A user with the DEPTACC role has at least one department; any other user has none.</summary>
public static class UserDepartmentCheck
{
    public const string Field = "departmentIds";
    public const string Required = "Choose at least one department.";
    public const string NotAllowed = "Only users with the DEPTACC role can be assigned departments.";
    public const string UnknownDepartment = "A chosen department does not exist.";

    /// <returns>The message for the chosen departments, or <see langword="null"/> when they are valid.</returns>
    public static async Task<string?> FindProblemAsync(
        IReadOnlyList<long> departmentIds,
        IReadOnlyList<Role> chosenRoles,
        IDepartmentRepository departments,
        CancellationToken cancellationToken)
    {
        var isAccountant = chosenRoles.Any(role => role.IsDepartmentAccountant);

        if (departmentIds.Count == 0)
        {
            return isAccountant ? Required : null;
        }

        if (!isAccountant)
        {
            return NotAllowed;
        }

        return await departments.CountExistingAsync(departmentIds, cancellationToken) == departmentIds.Count
            ? null
            : UnknownDepartment;
    }

    public static UserResult Unknown()
    {
        return new UserResult(
            UserStatus.Invalid,
            Errors: new Dictionary<string, string[]> { [Field] = [UnknownDepartment] });
    }
}
