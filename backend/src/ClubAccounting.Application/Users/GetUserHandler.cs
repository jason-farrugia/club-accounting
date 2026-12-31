using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Departments;
using ClubAccounting.Application.Roles;

namespace ClubAccounting.Application.Users;

public class GetUserHandler(
    IUserRepository users,
    IRoleRepository roles,
    IDepartmentRepository departments)
{
    public async Task<UserDetails?> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(id, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var held = await roles.GetForUsersAsync([id], cancellationToken);

        var assigned = await departments.GetIdsForUsersAsync([id], cancellationToken);

        return new UserDetails(user, [.. held[id]], [.. assigned[id]]);
    }
}
