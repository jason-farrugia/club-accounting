using ClubAccounting.Application.Tests.Authentication;
using ClubAccounting.Application.Tests.Departments;
using ClubAccounting.Application.Tests.Roles;
using ClubAccounting.Application.Users;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Users;

public class UserHandlerTests
{
    private const long CallerId = 2;

    private readonly FakeUserRepository _users = new();
    private readonly FakeRoleRepository _roles = new();
    private readonly FakeDepartmentRepository _departments = new();
    private readonly FakePasswordHasher _passwordHasher = new();
    private readonly User _admin = new("admin", "hash:old") { Id = 1 };
    private readonly User _caller = new("caller", "hash:old") { Id = CallerId };
    private readonly long _administratorRole;

    public UserHandlerTests()
    {
        _users.Users.AddRange([_admin, _caller]);
        _administratorRole = _roles.Add("ADMIN").Id;
    }

    [Fact]
    public async Task Creating_stores_the_hashed_password_and_the_roles()
    {
        var result = await CreateAsync(Data("new", roleIds: [_administratorRole]));

        Assert.Equal(UserStatus.Success, result.Status);
        Assert.Equal("hash:Abcdef1!", result.User!.User.PasswordHash);
        Assert.Equal([_administratorRole], _users.SavedRoleIds);
    }

    [Fact]
    public async Task An_unknown_role_is_invalid()
    {
        var result = await CreateAsync(Data("new", roleIds: [99]));

        Assert.Equal(UserStatus.Invalid, result.Status);
        Assert.Contains("roleIds", result.Errors!.Keys);
        Assert.Equal(0, _users.Saves);
    }

    [Fact]
    public async Task An_accountant_is_saved_with_distinct_departments()
    {
        var accountant = _roles.Add("DEPTACC").Id;
        var juniors = _departments.Add("JUNIORS").Id;

        var result = await CreateAsync(Data("new", roleIds: [accountant], departmentIds: [juniors, juniors]));

        Assert.Equal(UserStatus.Success, result.Status);
        Assert.Equal([juniors], result.User!.DepartmentIds);
        Assert.Equal([juniors], _users.SavedDepartmentIds);
    }

    [Theory]
    [InlineData(true, new long[0], "Choose at least one department.")]
    [InlineData(false, new long[] { 1 }, "Only users with the DEPTACC role can be assigned departments.")]
    [InlineData(true, new long[] { 1, 99 }, "A chosen department does not exist.")]
    public async Task Departments_must_fit_the_roles(bool isAccountant, long[] departmentIds, string message)
    {
        var accountant = _roles.Add("DEPTACC").Id;
        _departments.Add("JUNIORS");
        long[] roleIds = isAccountant ? [_administratorRole, accountant] : [_administratorRole];

        var created = await CreateAsync(Data("new", roleIds: roleIds, departmentIds: departmentIds));
        var updated = await UpdateAsync(CallerId, Data("caller", roleIds: roleIds, departmentIds: departmentIds));

        Assert.All([created, updated], result =>
        {
            Assert.Equal(UserStatus.Invalid, result.Status);
            Assert.Equal([message], result.Errors!["departmentIds"]);
        });
        Assert.Equal(0, _users.Saves);
    }

    [Fact]
    public async Task Removing_the_role_clears_the_departments()
    {
        var result = await UpdateAsync(CallerId, Data("caller", roleIds: [_administratorRole]));

        Assert.Equal(UserStatus.Success, result.Status);
        Assert.Empty(_users.SavedDepartmentIds!);
    }

    [Theory]
    [InlineData("CALLER", "new@club.org", UserStatus.DuplicateUsername)]
    [InlineData("new", "TAKEN@CLUB.ORG", UserStatus.DuplicateEmail)]
    public async Task A_taken_username_or_email_is_refused(string username, string email, UserStatus expected)
    {
        _caller.SetEmail("taken@club.org");
        _caller.Deactivate();

        Assert.Equal(expected, (await CreateAsync(Data(username, email))).Status);
        Assert.Equal(0, _users.Saves);
    }

    [Theory]
    [InlineData(null, "hash:old")]
    [InlineData("  ", "hash:old")]
    [InlineData("Changed-1", "hash:Changed-1")]
    public async Task Only_a_given_password_replaces_the_hash(string? password, string expected)
    {
        var result = await UpdateAsync(CallerId, Data("caller", password: password, roleIds: [_administratorRole]));

        Assert.Equal(UserStatus.Success, result.Status);
        Assert.Equal(expected, _caller.PasswordHash);
    }

    [Theory]
    [InlineData(null, UserStatus.Invalid)]
    [InlineData("1", UserStatus.Stale)]
    public async Task The_version_that_was_read_is_needed(string? version, UserStatus expected)
    {
        var result = await UpdateAsync(CallerId, Data("caller", roleIds: [_administratorRole]), version);

        Assert.Equal(expected, result.Status);
        Assert.Equal(0, _users.Saves);
    }

    [Theory]
    [InlineData("Admin", true, UserStatus.AdministratorRename)]
    [InlineData("root", true, UserStatus.AdministratorRename)]
    [InlineData("admin", false, UserStatus.AdministratorRoleRemoval)]
    public async Task The_admin_account_keeps_its_username_and_role(string username, bool keepRole, UserStatus expected)
    {
        var result = await UpdateAsync(1, Data(username, roleIds: keepRole ? [_administratorRole] : []));

        Assert.Equal(expected, result.Status);
        Assert.Equal(("admin", (string?)null), (_admin.Username, _admin.FirstName));
        Assert.Equal(0, _users.Saves);
    }

    [Fact]
    public async Task A_user_keeps_their_own_ADMIN_role()
    {
        var result = await UpdateAsync(CallerId, Data("caller"));

        Assert.Equal(UserStatus.OwnAdministratorRoleRemoval, result.Status);
        Assert.Null(_caller.FirstName);
        Assert.Equal(0, _users.Saves);
    }

    [Theory]
    [InlineData(1, UserStatus.AdministratorDeactivation)]
    [InlineData(CallerId, UserStatus.OwnDeactivation)]
    [InlineData(99, UserStatus.NotFound)]
    public async Task Some_users_cannot_be_deactivated(long id, UserStatus expected)
    {
        var handler = new DeactivateUserHandler(_users);

        Assert.Equal(expected, await handler.HandleAsync(CallerId, id, CancellationToken.None));
        Assert.All(_users.Users, user => Assert.True(user.IsActive));
    }

    [Fact]
    public async Task Deactivating_and_reactivating_survive_a_concurrent_change()
    {
        var user = new User("other", "hash") { Id = 3 };
        _users.Users.Add(user);
        _users.NextOutcomes.Enqueue(UserSaveOutcome.Stale);

        var deactivate = new DeactivateUserHandler(_users);
        Assert.Equal(UserStatus.Success, await deactivate.HandleAsync(CallerId, 3, CancellationToken.None));
        Assert.False(user.IsActive);

        _users.NextOutcomes.Enqueue(UserSaveOutcome.Stale);
        var reactivate = new ReactivateUserHandler(_users);
        Assert.Equal(UserStatus.Success, await reactivate.HandleAsync(3, CancellationToken.None));
        Assert.True(user.IsActive);
    }

    private static UserData Data(
        string username,
        string email = "someone@club.org",
        string? password = "Abcdef1!",
        long[]? roleIds = null,
        long[]? departmentIds = null)
    {
        return new UserData(username, "First", "Last", email, password, roleIds, departmentIds);
    }

    private Task<UserResult> CreateAsync(UserData data)
    {
        return new CreateUserHandler(_users, _roles, _departments, _passwordHasher).HandleAsync(data, CancellationToken.None);
    }

    private Task<UserResult> UpdateAsync(long id, UserData data, string? version = "0")
    {
        return new UpdateUserHandler(_users, _roles, _departments, _passwordHasher)
            .HandleAsync(CallerId, id, data, version, CancellationToken.None);
    }
}
