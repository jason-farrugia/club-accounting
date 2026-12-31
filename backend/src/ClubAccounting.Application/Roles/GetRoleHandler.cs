using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Roles;

public class GetRoleHandler(IRoleRepository roles)
{
    public Task<Role?> HandleAsync(long id, CancellationToken cancellationToken)
    {
        return roles.FindByIdAsync(id, cancellationToken);
    }
}
