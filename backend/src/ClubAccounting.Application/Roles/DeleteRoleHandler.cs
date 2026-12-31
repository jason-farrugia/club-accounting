namespace ClubAccounting.Application.Roles;

public class DeleteRoleHandler(IRoleRepository roles)
{
    public async Task<RoleStatus> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var role = await roles.FindByIdAsync(id, cancellationToken);

        if (role is null)
        {
            return RoleStatus.NotFound;
        }

        if (role.IsAdministrator)
        {
            return RoleStatus.ProtectedRole;
        }

        if (await roles.IsAssignedAsync(id, cancellationToken))
        {
            return RoleStatus.InUse;
        }

        return await roles.DeleteAsync(id, cancellationToken) switch
        {
            RoleDeleteOutcome.Deleted => RoleStatus.Success,
            RoleDeleteOutcome.InUse => RoleStatus.InUse,
            _ => RoleStatus.NotFound,
        };
    }
}
