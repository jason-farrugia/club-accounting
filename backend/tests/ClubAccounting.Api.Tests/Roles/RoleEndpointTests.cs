using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ClubAccounting.Api.Common;
using ClubAccounting.Api.Roles;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Api.Tests.Roles;

public sealed class RoleEndpointTests : IAsyncLifetime
{
    private const string Url = "/api/roles";

    private readonly ApiFactory _factory = new();
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        _client = _factory.CreateClient();
        var login = await _client.LoginAsync("admin", "pass");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();

        return Task.CompletedTask;
    }

    [Fact]
    public async Task A_created_role_can_be_read_back()
    {
        var response = await PostAsync(new string('c', 10), new string('d', 100));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<RoleResponse>())!;
        Assert.Equal($"{Url}/{created.Id}", response.Headers.Location!.ToString());
        var read = await _client.GetFromJsonAsync<RoleResponse>($"{Url}/{created.Id}");
        Assert.Equal(created, read);
        Assert.Equal(new string('c', 10), read!.Code);
        Assert.Equal(new string('d', 100), read.Description);
        Assert.Equal("0", read.Version);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task An_unknown_id_gets_404(string method)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), $"{Url}/99");

        if (method == "PUT")
        {
            request.Content = JsonContent.Create(new UpdateRoleRequest("A", "B", "0"));
        }

        Assert.Equal(HttpStatusCode.NotFound, (await _client.SendAsync(request)).StatusCode);
    }

    [Fact]
    public async Task The_list_returns_only_the_asked_page_by_code_with_the_total()
    {
        // With ADMIN and DEPTACC, twelve roles.
        await SeedAsync([.. Enumerable.Range(1, 10).Select(number => ($"R{number:00}", "Role"))]);

        var page = await ListAsync("?page=2&pageSize=10");

        Assert.Equal(12, page.TotalCount);
        Assert.Equal(["R09", "R10"], page.Items.Select(role => role.Code));
    }

    [Fact]
    public async Task A_page_past_the_end_is_empty_with_the_total()
    {
        var page = await ListAsync("?page=2147483647&pageSize=100");

        Assert.Empty(page.Items);
        Assert.Equal(2, page.TotalCount);
    }

    [Theory]
    [InlineData("treas", "TREASURER")]
    [InlineData("MONEY", "TREASURER")]
    [InlineData("%C3%BC", "CHAIR")]
    public async Task Search_matches_code_or_description_ignoring_case(string search, string expected)
    {
        await SeedAsync(("TREASURER", "Keeps the money"), ("CHAIR", "Prüft"));

        var page = await ListAsync($"?search={search}");

        Assert.Equal(expected, Assert.Single(page.Items).Code);
        Assert.Equal(1, page.TotalCount);
    }

    [Theory]
    [InlineData("?sort=code&direction=desc", "DEPTACC,c,B,ADMIN")]
    [InlineData("?sort=description", "ADMIN,c,DEPTACC,B")]
    [InlineData("?sort=description&direction=desc", "B,DEPTACC,c,ADMIN")]
    public async Task The_list_is_sorted_ignoring_case(string query, string expected)
    {
        await SeedAsync(("c", "beta"), ("B", "Gamma"));

        var page = await ListAsync(query);

        Assert.Equal(expected, string.Join(',', page.Items.Select(role => role.Code)));
    }

    [Theory]
    [InlineData("?sort=id", "sort")]
    [InlineData("?page=0", "page")]
    [InlineData("?pageSize=101", "pageSize")]
    [InlineData("?direction=sideways", "direction")]
    public async Task An_invalid_list_request_gets_400(string query, string field)
    {
        var response = await _client.GetAsync(Url + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([field], await ErrorFieldsAsync(response));
    }

    [Fact]
    public async Task Invalid_input_gets_400_for_each_field_and_stores_nothing()
    {
        var response = await PostAsync("12345678901", "  ");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["code", "description"], await ErrorFieldsAsync(response));
        Assert.Equal(2, await _factory.QueryAsync(db => db.Roles.CountAsync()));
    }

    [Fact]
    public async Task Invalid_input_is_refused_on_update()
    {
        var role = await CreateAsync("CHAIR", "Chair");

        var response = await PutAsync(role.Id, "", new string('d', 101), null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["code", "description", "version"], await ErrorFieldsAsync(response));
        Assert.Equal(role, await _client.GetFromJsonAsync<RoleResponse>($"{Url}/{role.Id}"));
    }

    [Fact]
    public async Task A_duplicate_code_in_another_case_gets_409()
    {
        await CreateAsync("TREASURER", "Treasurer");
        var chair = await CreateAsync("CHAIR", "Chair");

        await AssertConflictAsync(await PostAsync("treasurer", "Other"), "A role with this code already exists.");
        var update = await PutAsync(chair.Id, "Treasurer", "Chair", chair.Version);

        var problem = await AssertConflictAsync(update, "A role with this code already exists.");
        Assert.Equal("code", problem.GetProperty("field").GetString());
        Assert.Equal(4, await _factory.QueryAsync(db => db.Roles.CountAsync()));
    }

    [Theory]
    [InlineData("ADMIN")]
    [InlineData("DEPTACC")]
    public async Task A_system_role_cannot_be_deleted_or_renamed(string code)
    {
        var role = await FindAsync(code);

        await AssertConflictAsync(
            await _client.DeleteAsync($"{Url}/{role.Id}"),
            $"The {code} role cannot be deleted.");
        foreach (var other in new[] { code.ToLowerInvariant(), "OTHER" })
        {
            await AssertConflictAsync(
                await PutAsync(role.Id, other, role.Description, role.Version),
                $"The code of the {code} role cannot be changed.");
        }

        Assert.Equal(role, await FindAsync(code));
    }

    [Theory]
    [InlineData("ADMIN")]
    [InlineData("DEPTACC")]
    public async Task The_description_of_a_system_role_can_be_edited(string code)
    {
        var role = await FindAsync(code);

        var response = await PutAsync(role.Id, code, "Full access", role.Version);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Full access", (await FindAsync(code)).Description);
    }

    [Fact]
    public async Task A_role_that_a_user_holds_cannot_be_deleted()
    {
        var role = await CreateAsync("CHAIR", "Chair");
        await _factory.QueryAsync(async db =>
        {
            var user = new User("former", "hash");
            db.Users.Add(user);
            await db.SaveChangesAsync();
            db.UserRoles.Add(new UserRole(user.Id, role.Id));

            return await db.SaveChangesAsync();
        });

        await AssertConflictAsync(
            await _client.DeleteAsync($"{Url}/{role.Id}"),
            "The role cannot be deleted because users have it.");

        Assert.Equal(3, await _factory.QueryAsync(db => db.Roles.CountAsync()));
        Assert.Equal(2, await _factory.QueryAsync(db => db.UserRoles.CountAsync()));
    }

    [Fact]
    public async Task An_unused_role_is_deleted_and_its_code_can_be_used_again()
    {
        var role = await CreateAsync("CHAIR", "Chair");

        var response = await _client.DeleteAsync($"{Url}/{role.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"{Url}/{role.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await PostAsync("chair", "Again")).StatusCode);
    }

    [Fact]
    public async Task An_update_of_a_role_changed_in_the_meantime_gets_409()
    {
        var role = await CreateAsync("CHAIR", "Chair");

        // SQLite does not change the row version itself.
        await _factory.QueryAsync(db => db.Roles
            .Where(stored => stored.Id == role.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(stored => stored.RowVersion, 5UL)));

        await AssertConflictAsync(
            await PutAsync(role.Id, "CHAIR", "Changed", role.Version),
            "This role was changed by someone else. Reload it and try again.");

        Assert.Equal("Chair", (await _client.GetFromJsonAsync<RoleResponse>($"{Url}/{role.Id}"))!.Description);
    }

    private static async Task<IEnumerable<string>> ErrorFieldsAsync(HttpResponseMessage response)
    {
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        return problem.GetProperty("errors").EnumerateObject().Select(error => error.Name).Order().ToList();
    }

    private static async Task<JsonElement> AssertConflictAsync(HttpResponseMessage response, string title)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(title, problem.GetProperty("title").GetString());

        return problem;
    }

    private Task<int> SeedAsync(params (string Code, string Description)[] roles)
    {
        return _factory.QueryAsync(db =>
        {
            db.Roles.AddRange(roles.Select(role => new Role(role.Code, role.Description)));

            return db.SaveChangesAsync();
        });
    }

    private async Task<RoleResponse> FindAsync(string code)
    {
        return (await ListAsync(string.Empty)).Items.Single(role => role.Code == code);
    }

    private async Task<PagedResponse<RoleResponse>> ListAsync(string query)
    {
        return (await _client.GetFromJsonAsync<PagedResponse<RoleResponse>>(Url + query))!;
    }

    private Task<HttpResponseMessage> PostAsync(string code, string description)
    {
        return _client.PostAsJsonAsync(Url, new CreateRoleRequest(code, description));
    }

    private async Task<RoleResponse> CreateAsync(string code, string description)
    {
        var response = await PostAsync(code, description);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<RoleResponse>())!;
    }

    private Task<HttpResponseMessage> PutAsync(long id, string code, string description, string? version)
    {
        return _client.PutAsJsonAsync($"{Url}/{id}", new UpdateRoleRequest(code, description, version));
    }
}
