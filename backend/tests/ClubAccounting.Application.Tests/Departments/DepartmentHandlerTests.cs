using ClubAccounting.Application.Departments;

namespace ClubAccounting.Application.Tests.Departments;

public class DepartmentHandlerTests
{
    private readonly FakeDepartmentRepository _departments = new();

    [Fact]
    public async Task Values_at_the_limits_are_trimmed_and_keep_their_case()
    {
        var code = "Ab" + new string('c', 8);

        var result = await CreateAsync($"  {code} ", $" {new string('d', 100)}  ");

        Assert.Equal(DepartmentStatus.Success, result.Status);
        Assert.Equal((code, new string('d', 100)), (result.Department!.Code, result.Department.Description));
    }

    [Theory]
    [InlineData(null, "  ", "Code is required.", "Description is required.")]
    [InlineData("12345678901", null, "Code must be at most 10 characters.", "Description is required.")]
    public async Task Invalid_values_are_refused(string? code, string? description, string first, string second)
    {
        var result = await CreateAsync(code, description);

        Assert.Equal(DepartmentStatus.Invalid, result.Status);
        Assert.Equal([first], result.Errors!["code"]);
        Assert.Equal([second], result.Errors["description"]);
        Assert.Equal(0, _departments.Saves);
    }

    [Fact]
    public async Task A_code_taken_in_another_case_is_refused()
    {
        _departments.Add("JUNIORS");
        var other = _departments.Add("SENIORS");

        Assert.Equal(DepartmentStatus.DuplicateCode, (await CreateAsync("juniors", "Juniors")).Status);
        Assert.Equal(DepartmentStatus.DuplicateCode, (await UpdateAsync(other.Id, "Juniors")).Status);
        Assert.Equal(0, _departments.Saves);
    }

    [Fact]
    public async Task A_code_taken_while_saving_is_refused()
    {
        _departments.SaveOutcome = DepartmentSaveOutcome.DuplicateCode;

        Assert.Equal(DepartmentStatus.DuplicateCode, (await CreateAsync("JUNIORS", "Juniors")).Status);
    }

    [Theory]
    [InlineData(null, DepartmentStatus.Invalid)]
    [InlineData("1", DepartmentStatus.Stale)]
    [InlineData("0", DepartmentStatus.Success)]
    public async Task An_update_needs_the_current_version(string? version, DepartmentStatus expected)
    {
        var department = _departments.Add("JUNIORS");

        Assert.Equal(expected, (await UpdateAsync(department.Id, "JUNIORS", version)).Status);
    }

    [Fact]
    public async Task An_unknown_department_cannot_be_updated_or_deleted()
    {
        Assert.Equal(DepartmentStatus.NotFound, (await UpdateAsync(99, "A")).Status);
        Assert.Equal(DepartmentStatus.NotFound, await DeleteAsync(99));
    }

    [Fact]
    public async Task An_assigned_department_is_kept()
    {
        var department = _departments.Add("JUNIORS");
        _departments.Assignments.Add(new(7, department.Id));

        Assert.Equal(DepartmentStatus.InUse, await DeleteAsync(department.Id));
        Assert.Single(_departments.Departments);
    }

    [Fact]
    public async Task A_department_assigned_while_deleting_is_in_use()
    {
        _departments.DeleteOutcome = DepartmentDeleteOutcome.InUse;

        Assert.Equal(DepartmentStatus.InUse, await DeleteAsync(_departments.Add("JUNIORS").Id));
    }

    [Fact]
    public async Task An_unused_department_is_deleted()
    {
        var department = _departments.Add("JUNIORS");

        Assert.Equal(DepartmentStatus.Success, await DeleteAsync(department.Id));
        Assert.Empty(_departments.Departments);
    }

    private Task<DepartmentResult> CreateAsync(string? code, string? description)
    {
        return new CreateDepartmentHandler(_departments).HandleAsync(code, description, CancellationToken.None);
    }

    private Task<DepartmentResult> UpdateAsync(long id, string code, string? version = "0")
    {
        return new UpdateDepartmentHandler(_departments)
            .HandleAsync(id, code, "Changed", version, CancellationToken.None);
    }

    private Task<DepartmentStatus> DeleteAsync(long id)
    {
        return new DeleteDepartmentHandler(_departments).HandleAsync(id, CancellationToken.None);
    }
}
