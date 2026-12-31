using System.Globalization;
using ClubAccounting.Application.Common;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Departments;

public class UpdateDepartmentHandler(IDepartmentRepository departments)
{
    /// <param name="version">The row version that was read, as a decimal number.</param>
    public async Task<DepartmentResult> HandleAsync(
        long id,
        string? code,
        string? description,
        string? version,
        CancellationToken cancellationToken)
    {
        var input = CodeDescriptionInput.Trimmed(code, description);
        var errors = input.Validate(Department.CodeMaxLength, Department.DescriptionMaxLength);

        if (!ulong.TryParse(version, NumberStyles.None, CultureInfo.InvariantCulture, out var readVersion))
        {
            errors["version"] = ["The version that was read is required."];
        }

        if (errors.Count > 0)
        {
            return new DepartmentResult(DepartmentStatus.Invalid, Errors: errors);
        }

        var department = await departments.FindByIdAsync(id, cancellationToken);

        if (department is null)
        {
            return new DepartmentResult(DepartmentStatus.NotFound);
        }

        if (department.RowVersion != readVersion)
        {
            return new DepartmentResult(DepartmentStatus.Stale);
        }

        var sameCode = await departments.FindByCodeAsync(input.Code, cancellationToken);

        if (sameCode is not null && sameCode.Id != department.Id)
        {
            return new DepartmentResult(DepartmentStatus.DuplicateCode);
        }

        department.SetCode(input.Code);
        department.SetDescription(input.Description);

        return await departments.UpdateAsync(department, cancellationToken) switch
        {
            DepartmentSaveOutcome.Saved => new DepartmentResult(DepartmentStatus.Success, department),
            DepartmentSaveOutcome.DuplicateCode => new DepartmentResult(DepartmentStatus.DuplicateCode),
            _ => new DepartmentResult(DepartmentStatus.Stale),
        };
    }
}
