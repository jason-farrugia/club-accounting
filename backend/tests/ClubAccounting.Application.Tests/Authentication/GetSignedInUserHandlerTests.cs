using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Tests.Roles;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Authentication;

public class GetSignedInUserHandlerTests
{
    private readonly FakeUserRepository _users = new() { User = new User("admin", "hash") { Id = 7 } };
    private readonly FakeRoleRepository _roles = new();

    [Fact]
    public async Task A_user_is_returned_with_their_roles()
    {
        _roles.Assignments.Add(new UserRole(7, _roles.Add("ADMIN").Id));
        _roles.Assignments.Add(new UserRole(7, _roles.Add("TREASURER").Id));

        var user = await HandleAsync(7);

        Assert.Equal(7, user!.Id);
        Assert.Equal("admin", user.Username);
        Assert.Equal(["ADMIN", "TREASURER"], user.Roles);
    }

    [Fact]
    public async Task A_user_without_roles_has_an_empty_list()
    {
        _roles.Add("ADMIN");

        Assert.Empty((await HandleAsync(7))!.Roles);
    }

    [Fact]
    public async Task An_unknown_user_gives_nothing()
    {
        Assert.Null(await HandleAsync(8));
    }

    private Task<SignedInUser?> HandleAsync(long userId)
    {
        return new GetSignedInUserHandler(_users, _roles).HandleAsync(userId, CancellationToken.None);
    }
}
