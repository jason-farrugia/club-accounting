using ClubAccounting.Application.Roles;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Roles;

public class UpdateRoleHandlerTests
{
    private readonly FakeRoleRepository _roles = new();

    [Fact]
    public async Task A_role_is_changed()
    {
        var role = _roles.Add("OLD");

        var result = await UpdateAsync(role, " new ", " Changed ");

        Assert.Equal(RoleStatus.Success, result.Status);
        Assert.Equal(("new", "Changed"), (role.Code, role.Description));
    }

    [Fact]
    public async Task The_description_of_ADMIN_can_be_changed()
    {
        var role = _roles.Add("ADMIN");

        var result = await UpdateAsync(role, "ADMIN", "Boss");

        Assert.Equal(RoleStatus.Success, result.Status);
        Assert.Equal("Boss", role.Description);
    }

    [Theory]
    [InlineData("OTHER")]
    [InlineData("Admin")]
    public async Task The_code_of_ADMIN_cannot_be_changed(string code)
    {
        var role = _roles.Add("ADMIN");

        var result = await UpdateAsync(role, code, "Boss");

        Assert.Equal(RoleStatus.ProtectedRole, result.Status);
        Assert.Equal(("ADMIN", 0), (role.Code, _roles.Saves));
    }

    [Theory]
    [InlineData("OTHER", RoleStatus.ProtectedRole)]
    [InlineData("deptacc", RoleStatus.ProtectedRole)]
    [InlineData("DEPTACC", RoleStatus.Success)]
    public async Task DEPTACC_keeps_its_code_and_takes_a_new_description(string code, RoleStatus expected)
    {
        var role = _roles.Add("DEPTACC");

        var result = await UpdateAsync(role, code, "Changed");

        Assert.Equal(expected, result.Status);
        Assert.Equal("DEPTACC", role.Code);
    }

    [Fact]
    public async Task The_code_of_another_role_is_refused()
    {
        _roles.Add("TREASURER");
        var role = _roles.Add("CHAIR");

        var result = await UpdateAsync(role, "Treasurer", "Chair");

        Assert.Equal(RoleStatus.DuplicateCode, result.Status);
        Assert.Equal("CHAIR", role.Code);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("18446744073709551615")]
    public async Task Another_version_is_stale(string version)
    {
        var role = _roles.Add("CHAIR");

        var result = await UpdateAsync(role.Id, "CHAIR", "Changed", version);

        Assert.Equal(RoleStatus.Stale, result.Status);
        Assert.Equal("Description", role.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("-1")]
    [InlineData("abc")]
    public async Task A_missing_or_unreadable_version_is_invalid(string? version)
    {
        var result = await UpdateAsync(_roles.Add("CHAIR").Id, "CHAIR", "Changed", version);

        Assert.Equal(RoleStatus.Invalid, result.Status);
        Assert.Equal("version", Assert.Single(result.Errors!).Key);
    }

    [Fact]
    public async Task A_change_made_while_saving_is_stale()
    {
        var role = _roles.Add("CHAIR");
        _roles.SaveOutcome = RoleSaveOutcome.Stale;

        Assert.Equal(RoleStatus.Stale, (await UpdateAsync(role, "CHAIR", "Changed")).Status);
    }

    [Fact]
    public async Task An_unknown_id_is_not_found()
    {
        Assert.Equal(RoleStatus.NotFound, (await UpdateAsync(99, "A", "B", "0")).Status);
    }

    private Task<RoleResult> UpdateAsync(Role role, string code, string description)
    {
        return UpdateAsync(role.Id, code, description, "0");
    }

    private Task<RoleResult> UpdateAsync(long id, string code, string description, string? version)
    {
        return new UpdateRoleHandler(_roles).HandleAsync(id, code, description, version, CancellationToken.None);
    }
}
