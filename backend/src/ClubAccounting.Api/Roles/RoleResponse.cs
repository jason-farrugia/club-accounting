using System.Globalization;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Api.Roles;

/// <summary>The version is a string, because a JSON number would lose precision.</summary>
public record RoleResponse(long Id, string Code, string Description, string Version)
{
    public static RoleResponse From(Role role)
    {
        return new RoleResponse(
            role.Id,
            role.Code,
            role.Description,
            role.RowVersion.ToString(CultureInfo.InvariantCulture));
    }
}
