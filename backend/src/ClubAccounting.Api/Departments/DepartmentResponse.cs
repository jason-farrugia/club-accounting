using System.Globalization;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Api.Departments;

/// <summary>The version is a string, because a JSON number would lose precision.</summary>
public record DepartmentResponse(long Id, string Code, string Description, string Version)
{
    public static DepartmentResponse From(Department department)
    {
        return new DepartmentResponse(
            department.Id,
            department.Code,
            department.Description,
            department.RowVersion.ToString(CultureInfo.InvariantCulture));
    }
}
