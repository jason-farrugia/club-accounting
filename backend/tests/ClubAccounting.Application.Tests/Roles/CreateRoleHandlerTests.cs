using ClubAccounting.Application.Roles;

namespace ClubAccounting.Application.Tests.Roles;

public class CreateRoleHandlerTests
{
    private readonly FakeRoleRepository _roles = new();

    [Fact]
    public async Task A_role_is_trimmed_and_keeps_its_letter_case()
    {
        var result = await CreateAsync("  Treas  ", "  Keeps the money  ");

        Assert.Equal(RoleStatus.Success, result.Status);
        Assert.Equal("Treas", result.Role!.Code);
        Assert.Equal("Keeps the money", result.Role.Description);
    }

    [Fact]
    public async Task Values_at_the_limits_are_accepted()
    {
        var result = await CreateAsync(new string('c', 10), new string('d', 100));

        Assert.Equal(RoleStatus.Success, result.Status);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("   ", "   ")]
    [InlineData("12345678901", "01234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890")]
    public async Task Empty_or_too_long_values_are_refused_at_each_field(string? code, string? description)
    {
        var result = await CreateAsync(code, description);

        Assert.Equal(RoleStatus.Invalid, result.Status);
        Assert.Equal(["code", "description"], result.Errors!.Keys.Order());
        Assert.Empty(_roles.Roles);
    }

    [Fact]
    public async Task A_code_in_another_case_is_a_duplicate()
    {
        _roles.Add("TREASURER");

        var result = await CreateAsync("treasurer", "Other");

        Assert.Equal(RoleStatus.DuplicateCode, result.Status);
        Assert.Single(_roles.Roles);
    }

    [Fact]
    public async Task A_code_taken_while_saving_is_a_duplicate()
    {
        _roles.SaveOutcome = RoleSaveOutcome.DuplicateCode;

        Assert.Equal(RoleStatus.DuplicateCode, (await CreateAsync("A", "B")).Status);
    }

    private Task<RoleResult> CreateAsync(string? code, string? description)
    {
        return new CreateRoleHandler(_roles).HandleAsync(code, description, CancellationToken.None);
    }
}
