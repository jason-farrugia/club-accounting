using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Common;
using ClubAccounting.Application.Departments;
using ClubAccounting.Application.Roles;

namespace ClubAccounting.Application.Users;

public class ListUsersHandler(
    IUserRepository users,
    IRoleRepository roles,
    IDepartmentRepository departments)
{
    public const string UsernameSort = "username";
    public const string FirstNameSort = "firstName";
    public const string LastNameSort = "lastName";
    public const string EmailSort = "email";
    public const string StatusSort = "status";

    private static readonly string[] SortFields =
        [UsernameSort, FirstNameSort, LastNameSort, EmailSort, StatusSort];

    public async Task<UserListResult> HandleAsync(ListRequest request, CancellationToken cancellationToken)
    {
        var query = ListQuery.Create(request, SortFields, out var errors);

        if (query is null)
        {
            return new UserListResult(null, errors);
        }

        var page = await users.ListAsync(query, cancellationToken);
        long[] ids = [.. page.Items.Select(user => user.Id)];
        var held = await roles.GetForUsersAsync(ids, cancellationToken);
        var assigned = await departments.GetIdsForUsersAsync(ids, cancellationToken);
        UserDetails[] items =
            [.. page.Items.Select(user => new UserDetails(user, [.. held[user.Id]], [.. assigned[user.Id]]))];

        return new UserListResult(new PagedResult<UserDetails>(items, page.TotalCount), errors);
    }
}
