using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Users;

public class UserTests
{
    [Fact]
    public void A_new_user_is_active_and_can_be_deactivated_and_reactivated()
    {
        var user = new User("jcarter", "hash");
        Assert.True(user.IsActive);

        user.Deactivate();
        Assert.False(user.IsActive);

        user.Reactivate();
        Assert.True(user.IsActive);
    }

    [Fact]
    public void The_normalized_values_follow_every_change()
    {
        var user = new User("jcarter", "hash");

        user.SetUsername(" jamie ");
        user.SetName(" Jamie ", " Carter ");
        user.SetEmail(" Jamie@Club.org ");

        Assert.Equal(("jamie", "JAMIE"), (user.Username, user.NormalizedUsername));
        Assert.Equal(("Jamie", "JAMIE"), (user.FirstName, user.NormalizedFirstName));
        Assert.Equal(("Carter", "CARTER"), (user.LastName, user.NormalizedLastName));
        Assert.Equal(("Jamie@Club.org", "JAMIE@CLUB.ORG"), (user.Email, user.NormalizedEmail));
    }

    [Theory]
    [InlineData("admin", true)]
    [InlineData("Admin", true)]
    [InlineData("administrator", false)]
    public void The_admin_account_is_known_by_its_username(string username, bool expected)
    {
        Assert.Equal(expected, new User(username, "hash").IsAdministratorAccount);
    }
}
