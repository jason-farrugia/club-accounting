namespace ClubAccounting.Application.Roles;

public class DeleteRoleHandler(IRoleRepository roles)
{
    /// <returns>The outcome, with the role when it is protected.</returns>
    public async Task<RoleResult> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var role = await roles.FindByIdAsync(id, cancellationToken);

        if (role is null)
        {
            return new RoleResult(RoleStatus.NotFound);
        }

        if (role.IsSystem)
        {
            return new RoleResult(RoleStatus.ProtectedRole, role);
        }

        if (await roles.IsAssignedAsync(id, cancellationToken))
        {
            return new RoleResult(RoleStatus.InUse);
        }

        return await roles.DeleteAsync(id, cancellationToken) switch
        {
            RoleDeleteOutcome.Deleted => new RoleResult(RoleStatus.Success),
            RoleDeleteOutcome.InUse => new RoleResult(RoleStatus.InUse),
            _ => new RoleResult(RoleStatus.NotFound),
        };
    }
}
