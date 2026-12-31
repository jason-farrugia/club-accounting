using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ClubAccounting.Api.Common;
using ClubAccounting.Api.Departments;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Api.Tests.Users;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Api.Tests.Departments;

public sealed class DepartmentEndpointTests : IAsyncLifetime
{
    private const string Url = "/api/departments";

    private readonly ApiFactory _factory = new();
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        _client = await _factory.SignInAsync("admin", "pass");
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();

        return Task.CompletedTask;
    }

    [Fact]
    public async Task A_created_department_can_be_read_updated_and_deleted()
    {
        var response = await PostAsync(new string('c', 10), new string('d', 100));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<DepartmentResponse>())!;
        Assert.Equal($"{Url}/{created.Id}", response.Headers.Location!.ToString());
        Assert.Equal(created, await _client.GetFromJsonAsync<DepartmentResponse>($"{Url}/{created.Id}"));

        var updated = await PutAsync(created.Id, "NEW", "Changed", created.Version);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("NEW", (await updated.Content.ReadFromJsonAsync<DepartmentResponse>())!.Code);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"{Url}/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"{Url}/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await PostAsync("new", "Again")).StatusCode);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task An_unknown_id_gets_404(string method)
    {
        var response = await _client.SendAsync(Request(method, $"{Url}/99"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task The_list_is_paged_and_searched_by_description()
    {
        for (var number = 1; number <= 12; number++)
        {
            await CreateAsync($"D{number:00}", number == 3 ? "Youth teams" : "Department");
        }

        var page = await ListAsync(_client, "?page=2&pageSize=10");
        var found = await ListAsync(_client, "?search=YOUTH");

        Assert.Equal(12, page.TotalCount);
        Assert.Equal(["D11", "D12"], page.Items.Select(department => department.Code));
        Assert.Equal("D03", Assert.Single(found.Items).Code);
        Assert.Equal(1, found.TotalCount);
    }

    [Fact]
    public async Task The_list_is_sorted()
    {
        await CreateAsync("b", "Alpha");
        await CreateAsync("A", "Beta");

        var byDescription = await ListAsync(_client, "?sort=description");
        var descending = await ListAsync(_client, "?direction=desc");

        Assert.Equal(["b", "A"], byDescription.Items.Select(department => department.Code));
        Assert.Equal(["b", "A"], descending.Items.Select(department => department.Code));
    }

    [Theory]
    [InlineData("?sort=id")]
    [InlineData("?page=0")]
    [InlineData("?pageSize=101")]
    [InlineData("?direction=sideways")]
    public async Task An_invalid_list_request_gets_400(string query)
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.GetAsync(Url + query)).StatusCode);
    }

    [Fact]
    public async Task Invalid_input_gets_400_for_each_field_and_stores_nothing()
    {
        var response = await PostAsync("12345678901", "  ");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal(["code", "description"], errors.EnumerateObject().Select(error => error.Name).Order());
        Assert.False(await _factory.QueryAsync(db => db.Departments.AnyAsync()));
    }

    [Fact]
    public async Task A_duplicate_code_gets_409_at_the_code()
    {
        await CreateAsync("JUNIORS", "Juniors");
        var other = await CreateAsync("SENIORS", "Seniors");

        const string title = "A department with this code already exists.";
        var created = await AssertConflictAsync(await PostAsync("juniors", "Other"), title);
        await AssertConflictAsync(await PutAsync(other.Id, "Juniors", "Seniors", other.Version), title);

        Assert.Equal("code", created.GetProperty("field").GetString());
        Assert.Equal(2, await _factory.QueryAsync(db => db.Departments.CountAsync()));
    }

    [Fact]
    public async Task A_stale_update_gets_409()
    {
        var department = await CreateAsync("JUNIORS", "Juniors");

        // SQLite does not change the row version itself.
        await _factory.QueryAsync(db => db.Departments
            .ExecuteUpdateAsync(setters => setters.SetProperty(stored => stored.RowVersion, 5UL)));

        await AssertConflictAsync(
            await PutAsync(department.Id, "JUNIORS", "Changed", department.Version),
            "This department was changed by someone else. Reload it and try again.");
        Assert.Equal(
            "Juniors",
            (await _client.GetFromJsonAsync<DepartmentResponse>($"{Url}/{department.Id}"))!.Description);
    }

    [Fact]
    public async Task A_department_of_a_deactivated_user_cannot_be_deleted()
    {
        var department = await CreateAsync("JUNIORS", "Juniors");
        var user = await CreateAccountantAsync("former", department.Id);
        (await _client.PostAsync($"{UserApi.Url}/{user.Id}/deactivate", null)).EnsureSuccessStatusCode();

        await AssertConflictAsync(
            await _client.DeleteAsync($"{Url}/{department.Id}"),
            "The department cannot be deleted because users are assigned to it.");

        Assert.Equal(1, await _factory.QueryAsync(db => db.Departments.CountAsync()));
        Assert.Equal(1, await _factory.QueryAsync(db => db.UserDepartments.CountAsync()));
    }

    [Theory]
    [InlineData("GET", "")]
    [InlineData("GET", "/{id}")]
    [InlineData("POST", "")]
    [InlineData("PUT", "/{id}")]
    [InlineData("DELETE", "/{id}")]
    public async Task Without_a_token_or_a_role_nothing_is_read_or_changed(string method, string path)
    {
        var department = await CreateAsync("JUNIORS", "Juniors");
        (await _client.PostUserAsync("plain")).EnsureSuccessStatusCode();
        var plain = await _factory.SignInAsync("plain", UserApi.Password);
        var url = Url + path.Replace("{id}", department.Id.ToString());

        var anonymous = await _factory.CreateClient().SendAsync(Request(method, url));
        var refused = await plain.SendAsync(Request(method, url));

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        await AssertOnlyAsync(department);
    }

    [Theory]
    [InlineData("POST", false)]
    [InlineData("PUT", true)]
    [InlineData("PUT", false)]
    [InlineData("DELETE", true)]
    [InlineData("DELETE", false)]
    public async Task An_accountant_cannot_change_departments(string method, bool assigned)
    {
        var mine = await CreateAsync("MINE", "Mine");
        var theirs = await CreateAsync("THEIRS", "Theirs");
        await CreateAccountantAsync("accountant", mine.Id);
        var accountant = await _factory.SignInAsync("accountant", UserApi.Password);
        var id = assigned ? mine.Id : theirs.Id;

        var response = await accountant.SendAsync(Request(method, method == "POST" ? Url : $"{Url}/{id}"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var stored = await ListAsync(_client, string.Empty);
        Assert.Equal([mine, theirs], stored.Items);
    }

    [Fact]
    public async Task An_accountant_sees_only_the_assigned_departments()
    {
        var first = await CreateAsync("A1", "Teams");
        var other = await CreateAsync("B1", "Teams");
        var second = await CreateAsync("C1", "Grounds");
        await CreateAccountantAsync("accountant", first.Id, second.Id);
        var accountant = await _factory.SignInAsync("accountant", UserApi.Password);

        var all = await ListAsync(accountant, "?page=1&pageSize=1");
        var found = await ListAsync(accountant, "?search=teams");

        Assert.Equal(2, all.TotalCount);
        Assert.Equal([first], all.Items);
        Assert.Equal([first], found.Items);
        Assert.Equal(1, found.TotalCount);
        Assert.Equal(first, await accountant.GetFromJsonAsync<DepartmentResponse>($"{Url}/{first.Id}"));
        Assert.Equal(HttpStatusCode.NotFound, (await accountant.GetAsync($"{Url}/{other.Id}")).StatusCode);
    }

    [Fact]
    public async Task An_administrator_who_is_also_an_accountant_sees_all()
    {
        var mine = await CreateAsync("MINE", "Mine");
        await CreateAsync("THEIRS", "Theirs");
        var roles = await _factory.QueryAsync(db => db.Roles.Select(role => role.Id).ToArrayAsync());
        (await _client.PostUserAsync("both", roleIds: roles, departmentIds: [mine.Id])).EnsureSuccessStatusCode();
        var both = await _factory.SignInAsync("both", UserApi.Password);

        Assert.Equal(2, (await ListAsync(both, string.Empty)).TotalCount);
        Assert.Equal(HttpStatusCode.Created, (await both.PostAsJsonAsync(Url, new CreateDepartmentRequest("N", "N"))).StatusCode);
    }

    [Fact]
    public async Task An_accountant_without_assignments_gets_an_empty_list()
    {
        await CreateAsync("JUNIORS", "Juniors");
        var mine = await CreateAsync("MINE", "Mine");
        await CreateAccountantAsync("accountant", mine.Id);
        var accountant = await _factory.SignInAsync("accountant", UserApi.Password);
        await _factory.QueryAsync(db => db.UserDepartments.ExecuteDeleteAsync());

        var page = await ListAsync(accountant, string.Empty);

        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalCount);
    }

    [Fact]
    public async Task Changes_of_assignments_and_roles_apply_to_the_same_token()
    {
        var first = await CreateAsync("A1", "First");
        var second = await CreateAsync("B1", "Second");
        var user = await CreateAccountantAsync("accountant", first.Id);
        var accountant = await _factory.SignInAsync("accountant", UserApi.Password);

        var changed = await _client.PutUserAsync(user, departmentIds: [second.Id]);
        user = (await changed.Content.ReadFromJsonAsync<ClubAccounting.Api.Users.UserResponse>())!;
        Assert.Equal([second], (await ListAsync(accountant, string.Empty)).Items);

        await _factory.QueryAsync(db => db.UserRoles.Where(held => held.UserId == user.Id).ExecuteDeleteAsync());
        Assert.Equal(HttpStatusCode.Forbidden, (await accountant.GetAsync(Url)).StatusCode);
    }

    private static HttpRequestMessage Request(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);

        if (method == "POST")
        {
            request.Content = JsonContent.Create(new CreateDepartmentRequest("X", "Intruder"));
        }
        else if (method == "PUT")
        {
            request.Content = JsonContent.Create(new UpdateDepartmentRequest("X", "Intruder", "0"));
        }

        return request;
    }

    private static async Task<JsonElement> AssertConflictAsync(HttpResponseMessage response, string title)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(title, problem.GetProperty("title").GetString());

        return problem;
    }

    private static async Task<PagedResponse<DepartmentResponse>> ListAsync(HttpClient client, string query)
    {
        return (await client.GetFromJsonAsync<PagedResponse<DepartmentResponse>>(Url + query))!;
    }

    private async Task AssertOnlyAsync(DepartmentResponse department)
    {
        Assert.Equal([department], (await ListAsync(_client, string.Empty)).Items);
    }

    private async Task<ClubAccounting.Api.Users.UserResponse> CreateAccountantAsync(
        string username,
        params long[] departmentIds)
    {
        var role = await _factory.QueryAsync(db => db.Roles.SingleAsync(stored => stored.Code == Role.DepartmentAccountantCode));
        var response = await _client.PostUserAsync(username, roleIds: [role.Id], departmentIds: departmentIds);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<ClubAccounting.Api.Users.UserResponse>())!;
    }

    private Task<HttpResponseMessage> PostAsync(string code, string description)
    {
        return _client.PostAsJsonAsync(Url, new CreateDepartmentRequest(code, description));
    }

    private async Task<DepartmentResponse> CreateAsync(string code, string description)
    {
        var response = await PostAsync(code, description);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<DepartmentResponse>())!;
    }

    private Task<HttpResponseMessage> PutAsync(long id, string code, string description, string? version)
    {
        return _client.PutAsJsonAsync($"{Url}/{id}", new UpdateDepartmentRequest(code, description, version));
    }
}
