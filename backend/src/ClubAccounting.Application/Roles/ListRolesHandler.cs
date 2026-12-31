using ClubAccounting.Application.Common;

namespace ClubAccounting.Application.Roles;

public class ListRolesHandler(IRoleRepository roles)
{
    public const string CodeSort = "code";
    public const string DescriptionSort = "description";

    private static readonly string[] SortFields = [CodeSort, DescriptionSort];

    public async Task<RoleListResult> HandleAsync(ListRequest request, CancellationToken cancellationToken)
    {
        var query = ListQuery.Create(request, SortFields, out var errors);

        return new RoleListResult(
            query is null ? null : await roles.ListAsync(query, cancellationToken),
            errors);
    }
}
