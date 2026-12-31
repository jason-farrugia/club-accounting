using ClubAccounting.Application.Common;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Departments;

public class CreateDepartmentHandler(IDepartmentRepository departments)
{
    public async Task<DepartmentResult> HandleAsync(
        string? code,
        string? description,
        CancellationToken cancellationToken)
    {
        var input = CodeDescriptionInput.Trimmed(code, description);
        var errors = input.Validate(Department.CodeMaxLength, Department.DescriptionMaxLength);

        if (errors.Count > 0)
        {
            return new DepartmentResult(DepartmentStatus.Invalid, Errors: errors);
        }

        if (await departments.FindByCodeAsync(input.Code, cancellationToken) is not null)
        {
            return new DepartmentResult(DepartmentStatus.DuplicateCode);
        }

        var department = new Department(input.Code, input.Description);

        return await departments.AddAsync(department, cancellationToken) == DepartmentSaveOutcome.Saved
            ? new DepartmentResult(DepartmentStatus.Success, department)
            : new DepartmentResult(DepartmentStatus.DuplicateCode);
    }
}
