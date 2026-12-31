using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ClubAccounting.Api.Authentication;
using ClubAccounting.Api.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Api.Tests.Authorization;

public sealed class CurrentUserTests : IDisposable
{
    private const string Url = "/api/auth/me";

    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public CurrentUserTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task The_admin_gets_the_ADMIN_role()
    {
        await SignInAsync();

        var user = await _client.GetFromJsonAsync<CurrentUserResponse>(Url);

        Assert.Equal(await _factory.QueryAsync(db => db.Users.Select(stored => stored.Id).SingleAsync()), user!.Id);
        Assert.Equal("admin", user.Username);
        Assert.Equal(["ADMIN"], user.Roles);
    }

    [Fact]
    public async Task A_user_without_roles_gets_an_empty_list()
    {
        await SignInAsync();
        await _factory.QueryAsync(db => db.UserRoles.ExecuteDeleteAsync());

        var user = await _client.GetFromJsonAsync<CurrentUserResponse>(Url);

        Assert.Empty(user!.Roles);
    }

    [Fact]
    public async Task No_token_gets_401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync(Url)).StatusCode);
    }

    [Fact]
    public async Task A_deleted_user_gets_401()
    {
        await SignInAsync();
        await _factory.QueryAsync(db => db.Users.ExecuteDeleteAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync(Url)).StatusCode);
    }

    [Fact]
    public async Task The_login_response_holds_the_tokens_only()
    {
        var response = await _client.PostLoginAsync("admin", "pass");

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            ["accessToken", "expiresIn", "refreshToken"],
            body.EnumerateObject().Select(property => property.Name).Order());
    }

    private async Task SignInAsync()
    {
        var login = await _client.LoginAsync("admin", "pass");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
    }
}
