using System.Globalization;
using ClubAccounting.Application.Users;

namespace ClubAccounting.Api.Users;

/// <summary>A user without any password data. The version is a string, as a JSON number would lose precision.</summary>
public record UserResponse(
    long Id,
    string Username,
    string? FirstName,
    string? LastName,
    string? Email,
    bool IsActive,
    IReadOnlyList<UserRoleResponse> Roles,
    IReadOnlyList<long> DepartmentIds,
    string Version)
{
    public static UserResponse From(UserDetails details)
    {
        var user = details.User;

        return new UserResponse(
            user.Id,
            user.Username,
            user.FirstName,
            user.LastName,
            user.Email,
            user.IsActive,
            [.. details.Roles.Select(role => new UserRoleResponse(role.Id, role.Code))],
            details.DepartmentIds,
            user.RowVersion.ToString(CultureInfo.InvariantCulture));
    }
}
