using ClubAccounting.Application.Common;

namespace ClubAccounting.Application.Departments;

public class ListDepartmentsHandler(IDepartmentRepository departments, DepartmentAccess access)
{
    public const string CodeSort = "code";
    public const string DescriptionSort = "description";

    private static readonly string[] SortFields = [CodeSort, DescriptionSort];

    public async Task<DepartmentListResult> HandleAsync(
        long userId,
        ListRequest request,
        CancellationToken cancellationToken)
    {
        var query = ListQuery.Create(request, SortFields, out var errors);

        if (query is null)
        {
            return new DepartmentListResult(null, errors);
        }

        var scope = await access.GetScopeAsync(userId, cancellationToken);

        return new DepartmentListResult(await departments.ListAsync(query, scope, cancellationToken), errors);
    }
}
