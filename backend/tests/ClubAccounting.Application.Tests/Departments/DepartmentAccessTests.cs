using ClubAccounting.Application.Common;
using ClubAccounting.Application.Departments;
using ClubAccounting.Application.Tests.Roles;

namespace ClubAccounting.Application.Tests.Departments;

public class DepartmentAccessTests
{
    private const long UserId = 7;

    private readonly FakeRoleRepository _roles = new();
    private readonly FakeDepartmentRepository _departments = new();
    private readonly long _assigned;
    private readonly long _other;

    public DepartmentAccessTests()
    {
        _assigned = _departments.Add("JUNIORS").Id;
        _other = _departments.Add("SENIORS").Id;
    }

    [Theory]
    [InlineData("ADMIN", true, true)]
    [InlineData("ADMIN,DEPTACC", true, true)]
    [InlineData("DEPTACC", true, false)]
    [InlineData("deptacc", true, false)]
    [InlineData("CHAIR", false, false)]
    [InlineData("", false, false)]
    public async Task The_scope_follows_the_roles(string codes, bool seesAssigned, bool seesOther)
    {
        Hold(codes);
        _departments.Assignments.Add(new(UserId, _assigned));

        var scope = await Access().GetScopeAsync(UserId, CancellationToken.None);

        Assert.Equal((seesAssigned, seesOther), (scope.Includes(_assigned), scope.Includes(_other)));
    }

    [Fact]
    public async Task An_accountant_without_assignments_sees_nothing()
    {
        Hold("DEPTACC");

        var scope = await Access().GetScopeAsync(UserId, CancellationToken.None);

        Assert.False(scope.IsAll);
        Assert.Empty(scope.Ids);
    }

    [Fact]
    public async Task The_list_is_limited_to_the_scope()
    {
        Hold("DEPTACC");
        _departments.Assignments.Add(new(UserId, _assigned));

        var result = await new ListDepartmentsHandler(_departments, Access())
            .HandleAsync(UserId, new ListRequest(null, null, null, null, null), CancellationToken.None);

        Assert.Equal([_assigned], result.Page!.Items.Select(department => department.Id));
        Assert.Equal([_assigned], Assert.Single(_departments.Scopes).Ids);
    }

    [Fact]
    public async Task A_department_outside_the_scope_is_not_found()
    {
        Hold("DEPTACC");
        _departments.Assignments.Add(new(UserId, _assigned));
        var handler = new GetDepartmentHandler(_departments, Access());

        Assert.NotNull(await handler.HandleAsync(UserId, _assigned, CancellationToken.None));
        Assert.Null(await handler.HandleAsync(UserId, _other, CancellationToken.None));
    }

    private DepartmentAccess Access()
    {
        return new DepartmentAccess(_roles, _departments);
    }

    private void Hold(string codes)
    {
        foreach (var code in codes.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            _roles.Assignments.Add(new(UserId, _roles.Add(code).Id));
        }
    }
}
