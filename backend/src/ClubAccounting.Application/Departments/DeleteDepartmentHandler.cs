namespace ClubAccounting.Application.Departments;

public class DeleteDepartmentHandler(IDepartmentRepository departments)
{
    public async Task<DepartmentStatus> HandleAsync(long id, CancellationToken cancellationToken)
    {
        if (await departments.FindByIdAsync(id, cancellationToken) is null)
        {
            return DepartmentStatus.NotFound;
        }

        if (await departments.IsAssignedAsync(id, cancellationToken))
        {
            return DepartmentStatus.InUse;
        }

        return await departments.DeleteAsync(id, cancellationToken) switch
        {
            DepartmentDeleteOutcome.Deleted => DepartmentStatus.Success,
            DepartmentDeleteOutcome.InUse => DepartmentStatus.InUse,
            _ => DepartmentStatus.NotFound,
        };
    }
}
