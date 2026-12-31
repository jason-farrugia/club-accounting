using ClubAccounting.Application.Roles;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Roles;

public class DeleteRoleHandlerTests
{
    private readonly FakeRoleRepository _roles = new();

    [Fact]
    public async Task An_unused_role_is_deleted()
    {
        var role = _roles.Add("CHAIR");

        Assert.Equal(RoleStatus.Success, await DeleteAsync(role.Id));
        Assert.Empty(_roles.Roles);
    }

    [Fact]
    public async Task ADMIN_cannot_be_deleted()
    {
        var role = _roles.Add("ADMIN");

        Assert.Equal(RoleStatus.ProtectedRole, await DeleteAsync(role.Id));
        Assert.Single(_roles.Roles);
    }

    [Fact]
    public async Task DEPTACC_cannot_be_deleted_and_is_returned()
    {
        var role = _roles.Add("deptacc");

        var result = await new DeleteRoleHandler(_roles).HandleAsync(role.Id, CancellationToken.None);

        Assert.Equal((RoleStatus.ProtectedRole, role), (result.Status, result.Role));
        Assert.Single(_roles.Roles);
    }

    [Fact]
    public async Task A_role_in_use_is_kept()
    {
        var role = _roles.Add("CHAIR");
        _roles.Assignments.Add(new UserRole(7, role.Id));

        Assert.Equal(RoleStatus.InUse, await DeleteAsync(role.Id));
        Assert.Single(_roles.Roles);
        Assert.Single(_roles.Assignments);
    }

    [Fact]
    public async Task A_role_assigned_while_deleting_is_in_use()
    {
        _roles.DeleteOutcome = RoleDeleteOutcome.InUse;

        Assert.Equal(RoleStatus.InUse, await DeleteAsync(_roles.Add("CHAIR").Id));
    }

    [Fact]
    public async Task An_unknown_id_is_not_found()
    {
        Assert.Equal(RoleStatus.NotFound, await DeleteAsync(99));
    }

    private async Task<RoleStatus> DeleteAsync(long id)
    {
        return (await new DeleteRoleHandler(_roles).HandleAsync(id, CancellationToken.None)).Status;
    }
}
