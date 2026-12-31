using ClubAccounting.Application.Users;

namespace ClubAccounting.Application.Tests.Users;

public class UserInputTests
{
    [Fact]
    public void Values_are_trimmed_but_the_password_is_not()
    {
        var input = UserInput.From(new UserData(" u ", " f ", " l ", " a@b.org ", " Abcdef1! ", [2, 2, 3]));

        Assert.Equal(("u", "f", "l", "a@b.org"), (input.Username, input.FirstName, input.LastName, input.Email));
        Assert.Equal(" Abcdef1! ", input.Password);
        Assert.Equal([2, 3], input.RoleIds);
        Assert.Empty(input.Validate(passwordRequired: true));
    }

    [Fact]
    public void Missing_values_get_a_message_each()
    {
        var errors = UserInput.From(new UserData(null, " ", null, "", null, null)).Validate(passwordRequired: true);

        Assert.Equal(
            ["email", "firstName", "lastName", "password", "username"],
            errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["First name is required."], errors["firstName"]);
    }

    [Fact]
    public void Too_long_values_get_a_message_each()
    {
        var data = new UserData(
            new string('u', 257),
            new string('f', 101),
            new string('l', 101),
            new string('e', 251) + "@b.org",
            "Abcdef1!",
            null);

        var errors = UserInput.From(data).Validate(passwordRequired: true);

        Assert.Equal(["email", "firstName", "lastName", "username"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("taylor@example.org", true)]
    [InlineData("a.b+c@sub.example.org", true)]
    [InlineData("taylor@example", false)]
    [InlineData("taylor", false)]
    [InlineData("tay lor@example.org", false)]
    [InlineData("a@b@example.org", false)]
    [InlineData("a@.org", false)]
    [InlineData("a@example.", false)]
    public void The_email_needs_the_form_of_an_address(string email, bool valid)
    {
        var errors = Validate(email: email);

        Assert.Equal(valid, !errors.ContainsKey("email"));
    }

    [Theory]
    [InlineData("Abcde1!")]
    [InlineData("abcdef1!")]
    [InlineData("ABCDEF1!")]
    [InlineData("Abcdefg!")]
    [InlineData("Abcdefg1")]
    public void A_weak_password_is_refused(string password)
    {
        Assert.Equal([PasswordRule.Message], Validate(password: password)["password"]);
    }

    [Theory]
    [InlineData("Abcdef1!")]
    [InlineData("Abcdef1 ")]
    public void A_strong_password_is_accepted(string password)
    {
        Assert.Empty(Validate(password: password));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("        ")]
    public void A_blank_password_is_only_refused_when_one_is_required(string? password)
    {
        Assert.Empty(Validate(password: password, passwordRequired: false));
        Assert.Equal(["Password is required."], Validate(password: password)["password"]);
    }

    private static Dictionary<string, string[]> Validate(
        string email = "a@b.org",
        string? password = "Abcdef1!",
        bool passwordRequired = true)
    {
        return UserInput.From(new UserData("u", "f", "l", email, password, null)).Validate(passwordRequired);
    }
}
