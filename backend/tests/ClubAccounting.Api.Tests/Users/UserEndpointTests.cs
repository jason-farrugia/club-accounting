using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ClubAccounting.Api.Common;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Api.Users;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using static ClubAccounting.Api.Tests.Users.UserApi;

namespace ClubAccounting.Api.Tests.Users;

public sealed class UserEndpointTests : IAsyncLifetime
{
    private readonly ApiFactory _factory = new();
    private HttpClient _client = null!;
    private long _administratorRole;

    public async Task InitializeAsync()
    {
        _client = await _factory.SignInAsync("admin", "pass");
        _administratorRole = await _factory.QueryAsync(db => db.Roles.Where(role => role.Code == "ADMIN").Select(role => role.Id).SingleAsync());
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();

        return Task.CompletedTask;
    }

    [Fact]
    public async Task A_created_user_can_be_read_back_and_can_sign_in()
    {
        var chair = await AddRoleAsync("CHAIR");

        var response = await _client.PostUserAsync("jcarter", roleIds: [_administratorRole, chair]);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<UserResponse>())!;
        Assert.Equal($"{Url}/{created.Id}", response.Headers.Location!.ToString());
        var read = await ReadAsync(created.Id);
        Assert.Equal(("jcarter", "First", "Last", "jcarter@club.org", true), (read.Username, read.FirstName, read.LastName, read.Email, read.IsActive));
        Assert.Equal(["ADMIN", "CHAIR"], read.Roles.Select(role => role.Code));
        await _factory.SignInAsync("jcarter", Password);
    }

    [Fact]
    public async Task Departments_are_assigned_replaced_and_read_back()
    {
        var accountant = await AccountantRoleAsync();
        var juniors = await AddDepartmentAsync("JUNIORS");
        var seniors = await AddDepartmentAsync("SENIORS");
        var youth = await AddDepartmentAsync("YOUTH");

        var response = await _client.PostUserAsync("jcarter", roleIds: [accountant], departmentIds: [seniors, juniors]);

        response.EnsureSuccessStatusCode();
        var created = (await response.Content.ReadFromJsonAsync<UserResponse>())!;
        var read = await ReadAsync(created.Id);
        Assert.Equal([juniors, seniors], read.DepartmentIds);
        var listed = await _client.GetFromJsonAsync<PagedResponse<UserResponse>>($"{Url}?search=jcarter");
        Assert.Equal([juniors, seniors], Assert.Single(listed!.Items).DepartmentIds);

        (await _client.PutUserAsync(read, departmentIds: [youth, seniors])).EnsureSuccessStatusCode();
        Assert.Equal([seniors, youth], (await ReadAsync(created.Id)).DepartmentIds);
    }

    [Fact]
    public async Task A_change_of_departments_alone_marks_the_user_as_changed()
    {
        var accountant = await AccountantRoleAsync();
        var juniors = await AddDepartmentAsync("JUNIORS");
        var seniors = await AddDepartmentAsync("SENIORS");
        var response = await _client.PostUserAsync("jcarter", roleIds: [accountant], departmentIds: [juniors]);
        var user = (await response.Content.ReadFromJsonAsync<UserResponse>())!;
        var before = await StoredAsync(user.Id);

        (await _client.PutUserAsync(user, departmentIds: [seniors])).EnsureSuccessStatusCode();

        Assert.True((await StoredAsync(user.Id)).UpdatedAt > before.UpdatedAt);
    }

    [Fact]
    public async Task Deactivating_and_reactivating_keep_the_departments()
    {
        var accountant = await AccountantRoleAsync();
        var juniors = await AddDepartmentAsync("JUNIORS");
        var response = await _client.PostUserAsync("jcarter", roleIds: [accountant], departmentIds: [juniors]);
        var user = (await response.Content.ReadFromJsonAsync<UserResponse>())!;

        await SetActiveAsync(user.Id, "deactivate");
        await SetActiveAsync(user.Id, "reactivate");

        Assert.Equal([juniors], (await ReadAsync(user.Id)).DepartmentIds);
    }

    [Fact]
    public async Task Refused_departments_store_nothing()
    {
        var accountant = await AccountantRoleAsync();
        var juniors = await AddDepartmentAsync("JUNIORS");

        await AssertDepartmentErrorAsync(
            await _client.PostUserAsync("jcarter", roleIds: [accountant]),
            "Choose at least one department.");
        await AssertDepartmentErrorAsync(
            await _client.PostUserAsync("jcarter", departmentIds: [juniors]),
            "Only users with the DEPTACC role can be assigned departments.");
        await AssertDepartmentErrorAsync(
            await _client.PostUserAsync("jcarter", roleIds: [accountant], departmentIds: [juniors, 99]),
            "A chosen department does not exist.");

        Assert.Equal(1, await _factory.QueryAsync(db => db.Users.CountAsync()));
        Assert.False(await _factory.QueryAsync(db => db.UserDepartments.AnyAsync()));
    }

    [Fact]
    public async Task Removing_the_role_removes_the_assignments_and_frees_the_department()
    {
        var accountant = await AccountantRoleAsync();
        var juniors = await AddDepartmentAsync("JUNIORS");
        var response = await _client.PostUserAsync("jcarter", roleIds: [accountant], departmentIds: [juniors]);
        var user = (await response.Content.ReadFromJsonAsync<UserResponse>())!;

        (await _client.PutUserAsync(user, roleIds: [], departmentIds: [])).EnsureSuccessStatusCode();

        Assert.Empty((await ReadAsync(user.Id)).DepartmentIds);
        Assert.Equal(
            HttpStatusCode.NoContent,
            (await _client.DeleteAsync($"/api/departments/{juniors}")).StatusCode);
    }

    private static async Task AssertDepartmentErrorAsync(HttpResponseMessage response, string message)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal(message, errors.GetProperty("departmentIds")[0].GetString());
    }

    private Task<long> AccountantRoleAsync()
    {
        return _factory.QueryAsync(db => db.Roles.Where(role => role.Code == "DEPTACC")
            .Select(role => role.Id)
            .SingleAsync());
    }

    private Task<long> AddDepartmentAsync(string code)
    {
        return _factory.QueryAsync(async db =>
        {
            var department = new Department(code, code);
            db.Departments.Add(department);
            await db.SaveChangesAsync();

            return department.Id;
        });
    }

    [Fact]
    public async Task An_update_replaces_the_roles_and_marks_the_user_as_changed()
    {
        var chair = await AddRoleAsync("CHAIR");
        var user = await _client.CreateUserAsync("jcarter", _administratorRole);
        var before = await StoredAsync(user.Id);

        var response = await _client.PutUserAsync(user, roleIds: [chair]);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["CHAIR"], (await ReadAsync(user.Id)).Roles.Select(role => role.Code));
        Assert.True((await StoredAsync(user.Id)).UpdatedAt > before.UpdatedAt);
    }

    [Fact]
    public async Task Invalid_values_and_unknown_roles_store_nothing()
    {
        var invalid = await _client.PostUserAsync("jcarter", "taylor@example", firstName: "", lastName: new string('l', 101));
        var unknownRole = await _client.PostUserAsync("jcarter", roleIds: [99]);

        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        var errors = (await invalid.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal(["email", "firstName", "lastName"], errors.EnumerateObject().Select(error => error.Name).Order());
        Assert.Equal(HttpStatusCode.BadRequest, unknownRole.StatusCode);
        Assert.Equal(1, await _factory.QueryAsync(db => db.Users.CountAsync()));
    }

    [Theory]
    [InlineData("JCarter", "new@club.org", UserProblems.DuplicateUsername, "username")]
    [InlineData("other", "JCARTER@club.org", UserProblems.DuplicateEmail, "email")]
    public async Task A_taken_username_or_email_of_an_inactive_user_is_refused(
        string username,
        string email,
        string title,
        string field)
    {
        var user = await _client.CreateUserAsync("jcarter");
        await SetActiveAsync(user.Id, "deactivate");

        var response = await _client.PostUserAsync(username, email);

        var problem = await AssertConflictAsync(response, title);
        Assert.Equal(field, problem.GetProperty("field").GetString());
    }

    [Fact]
    public async Task An_old_version_is_refused_and_nothing_is_overwritten()
    {
        var user = await _client.CreateUserAsync("jcarter");

        var response = await _client.PutUserAsync(user with { Version = "7" }, email: "new@club.org");

        await AssertConflictAsync(response, UserProblems.Stale);
        Assert.Equal("jcarter@club.org", (await ReadAsync(user.Id)).Email);
    }

    [Fact]
    public async Task A_blank_password_keeps_the_old_one_and_a_new_one_replaces_it()
    {
        var user = await _client.CreateUserAsync("jcarter");

        (await _client.PutUserAsync(user, password: "")).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync("jcarter", Password));

        (await _client.PutUserAsync(await ReadAsync(user.Id), password: "Changed-pass2")).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Forbidden, await LoginStatusAsync("jcarter", Password));
        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync("jcarter", "Changed-pass2"));
    }

    [Fact]
    public async Task A_user_from_before_names_existed_must_supply_them()
    {
        var admin = await AdminAsync();
        Assert.Null(admin.FirstName);
        Assert.Null(admin.Email);

        var response = await _client.PutAsJsonAsync(
            $"{Url}/{admin.Id}",
            new UpdateUserRequest("admin", null, "Last", "a@club.org", null, [_administratorRole], [], admin.Version));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        (await _client.PutUserAsync(admin, email: "ada@club.org")).EnsureSuccessStatusCode();
        Assert.Equal("ada@club.org", (await AdminAsync()).Email);
        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync("admin", "pass"));
    }

    [Fact]
    public async Task Deactivating_and_reactivating_keep_the_data_and_can_be_repeated()
    {
        var user = await _client.CreateUserAsync("jcarter", _administratorRole);
        (await _client.PutPhotoAsync(user.Id, Jpeg)).EnsureSuccessStatusCode();

        await SetActiveAsync(user.Id, "deactivate");
        await SetActiveAsync(user.Id, "deactivate");

        var inactive = await ReadAsync(user.Id);
        Assert.False(inactive.IsActive);
        Assert.Equal(["ADMIN"], inactive.Roles.Select(role => role.Code));
        Assert.Equal(Jpeg, await _client.GetByteArrayAsync($"{Url}/{user.Id}/photo"));

        await SetActiveAsync(user.Id, "reactivate");
        await SetActiveAsync(user.Id, "reactivate");

        Assert.True((await ReadAsync(user.Id)).IsActive);
        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync("jcarter", Password));
    }

    [Theory]
    [InlineData("GET", "")]
    [InlineData("PUT", "")]
    [InlineData("POST", "/deactivate")]
    [InlineData("POST", "/reactivate")]
    public async Task An_unknown_id_gets_404(string method, string action)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), $"{Url}/99{action}");

        if (method == "PUT")
        {
            request.Content = JsonContent.Create(
                new UpdateUserRequest("u", "f", "l", "a@b.org", null, [], [], "0"));
        }

        Assert.Equal(HttpStatusCode.NotFound, (await _client.SendAsync(request)).StatusCode);
    }

    [Theory]
    [InlineData("Admin", null, UserProblems.AdministratorRename)]
    [InlineData(null, "none", UserProblems.AdministratorRoleRemoval)]
    public async Task Another_administrator_cannot_rename_admin_or_remove_its_role(
        string? username,
        string? roles,
        string title)
    {
        var other = await OtherAdministratorAsync();
        var admin = await AdminAsync();

        var response = await other.PutUserAsync(admin, username: username, roleIds: roles is null ? null : []);

        await AssertConflictAsync(response, title);
        Assert.Equivalent(admin, await AdminAsync(), strict: true);
    }

    [Fact]
    public async Task Another_administrator_cannot_deactivate_admin()
    {
        var other = await OtherAdministratorAsync();
        var admin = await AdminAsync();

        var response = await other.PostAsync($"{Url}/{admin.Id}/deactivate", null);

        await AssertConflictAsync(response, UserProblems.AdministratorDeactivation);
        Assert.True((await AdminAsync()).IsActive);
    }

    [Fact]
    public async Task Users_cannot_deactivate_themselves_or_remove_their_own_role()
    {
        var other = await OtherAdministratorAsync();
        var self = (await ListAsync("?search=other")).Items.Single();

        await AssertConflictAsync(
            await other.PostAsync($"{Url}/{self.Id}/deactivate", null),
            UserProblems.OwnDeactivation);
        await AssertConflictAsync(
            await other.PutUserAsync(self, email: "changed@club.org", roleIds: []),
            UserProblems.OwnAdministratorRoleRemoval);

        Assert.Equivalent(self, await ReadAsync(self.Id), strict: true);
    }

    [Theory]
    [InlineData("JCAR", "jcarter")]
    [InlineData("jamie", "jcarter")]
    [InlineData("CARTWRIGHT", "jcarter")]
    [InlineData("%40elsewhere", "jcarter")]
    public async Task Search_matches_username_names_and_email_ignoring_case(string search, string expected)
    {
        (await _client.PostUserAsync("jcarter", "j@elsewhere.org", "Jamie", "Cartwright")).EnsureSuccessStatusCode();
        await _client.CreateUserAsync("unrelated");

        var page = await ListAsync($"?search={search}");

        Assert.Equal([expected], page.Items.Select(user => user.Username));
    }

    [Theory]
    [InlineData("username", "admin,bravo,carol")]
    [InlineData("firstName", "admin,carol,bravo")]
    [InlineData("lastName", "admin,bravo,carol")]
    [InlineData("email", "admin,carol,bravo")]
    [InlineData("status", "admin,carol,bravo")]
    public async Task The_list_sorts_by_each_field_both_ways(string sort, string ascending)
    {
        (await _client.PostUserAsync("bravo", "z@club.org", "Zoe", "Adams")).EnsureSuccessStatusCode();
        (await _client.PostUserAsync("carol", "a@club.org", "Amy", "Brown")).EnsureSuccessStatusCode();
        await SetActiveAsync((await ListAsync("?search=bravo")).Items.Single().Id, "deactivate");

        var up = await ListAsync($"?sort={sort}");
        var down = await ListAsync($"?sort={sort}&direction=desc");

        Assert.Equal(ascending.Split(','), up.Items.Select(user => user.Username));
        // Ties are by username in both directions.
        var expectedDown = sort == "status" ? ["bravo", "admin", "carol"] : ascending.Split(',').Reverse();
        Assert.Equal(expectedDown, down.Items.Select(user => user.Username));
    }

    [Fact]
    public async Task The_list_returns_only_the_asked_page_with_the_total()
    {
        foreach (var number in Enumerable.Range(1, 11))
        {
            await _client.CreateUserAsync($"user{number:00}");
        }

        var page = await ListAsync("?page=2&pageSize=10");

        Assert.Equal(12, page.TotalCount);
        Assert.Equal(["user10", "user11"], page.Items.Select(user => user.Username));
    }

    [Theory]
    [InlineData("?page=0")]
    [InlineData("?pageSize=101")]
    [InlineData("?sort=passwordHash")]
    [InlineData("?direction=up")]
    public async Task Invalid_list_parameters_get_400(string query)
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.GetAsync(Url + query)).StatusCode);
    }

    [Fact]
    public async Task No_response_or_log_holds_a_password_or_hash()
    {
        var created = await _client.PostUserAsync("jcarter");
        var user = (await created.Content.ReadFromJsonAsync<UserResponse>())!;
        var updated = await _client.PutUserAsync(user, password: "Changed-pass2");
        var hashes = await _factory.QueryAsync(db => db.Users.Select(stored => stored.PasswordHash).ToListAsync());
        var texts = new List<string>
        {
            await created.Content.ReadAsStringAsync(),
            await updated.Content.ReadAsStringAsync(),
            await _client.GetStringAsync(Url),
            await _client.GetStringAsync($"{Url}/{user.Id}"),
        };
        texts.AddRange(_factory.Logs.Entries.Select(entry => entry.Message));

        foreach (var secret in hashes.Append(Password).Append("Changed-pass2"))
        {
            Assert.All(texts, text => Assert.DoesNotContain(secret, text));
        }

        Assert.DoesNotContain(texts.Take(4), text => text.Contains("password", StringComparison.OrdinalIgnoreCase));
    }

    private async Task<long> AddRoleAsync(string code)
    {
        return await _factory.QueryAsync(async db =>
        {
            var role = new Role(code, code);
            db.Roles.Add(role);
            await db.SaveChangesAsync();

            return role.Id;
        });
    }

    private async Task<HttpClient> OtherAdministratorAsync()
    {
        await _client.CreateUserAsync("other", _administratorRole);

        return await _factory.SignInAsync("other", Password);
    }

    private async Task<UserResponse> AdminAsync()
    {
        return (await ListAsync("?search=admin")).Items.Single();
    }

    private async Task<PagedResponse<UserResponse>> ListAsync(string query)
    {
        return (await _client.GetFromJsonAsync<PagedResponse<UserResponse>>(Url + query))!;
    }

    private async Task<UserResponse> ReadAsync(long id)
    {
        return (await _client.GetFromJsonAsync<UserResponse>($"{Url}/{id}"))!;
    }

    private Task<User> StoredAsync(long id)
    {
        return _factory.QueryAsync(db => db.Users.SingleAsync(user => user.Id == id));
    }

    private async Task SetActiveAsync(long id, string action)
    {
        var response = await _client.PostAsync($"{Url}/{id}/{action}", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private async Task<HttpStatusCode> LoginStatusAsync(string username, string password)
    {
        using var client = _factory.CreateClient();

        return (await client.PostLoginAsync(username, password)).StatusCode;
    }

    private static async Task<JsonElement> AssertConflictAsync(HttpResponseMessage response, string title)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(title, problem.GetProperty("title").GetString());

        return problem;
    }
}
