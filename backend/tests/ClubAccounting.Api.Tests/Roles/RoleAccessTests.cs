using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ClubAccounting.Api.Roles;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using ClubAccounting.Infrastructure.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ClubAccounting.Api.Tests.Roles;

public sealed class RoleAccessTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public RoleAccessTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }

    public static TheoryData<string, string> Endpoints => new()
    {
        { "GET", "/api/roles" },
        { "GET", "/api/roles/1" },
        { "POST", "/api/roles" },
        { "PUT", "/api/roles/1" },
        { "DELETE", "/api/roles/1" },
    };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task A_user_without_the_role_gets_403_and_changes_nothing(string method, string url)
    {
        await SignInAsync();
        await RemoveRolesFromUsersAsync();

        var response = await SendAsync(method, url);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var roles = await _factory.QueryAsync(db => db.Roles.OrderBy(role => role.Code).ToListAsync());
        Assert.Equal(
            [("ADMIN", "Administrator"), ("DEPTACC", "Department Accountant")],
            roles.Select(role => (role.Code, role.Description)));
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task No_token_gets_401(string method, string url)
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await SendAsync(method, url)).StatusCode);
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task An_expired_token_gets_401(string method, string url)
    {
        SetToken(IssueToken(ApiFactory.SigningKey, TimeSpan.FromMinutes(-16)));

        Assert.Equal(HttpStatusCode.Unauthorized, (await SendAsync(method, url)).StatusCode);
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task A_token_signed_with_another_key_gets_401(string method, string url)
    {
        SetToken(IssueToken(ApiFactory.NewSigningKey(), TimeSpan.Zero));

        Assert.Equal(HttpStatusCode.Unauthorized, (await SendAsync(method, url)).StatusCode);
    }

    [Fact]
    public async Task Removing_the_role_takes_effect_with_the_same_token()
    {
        await SignInAsync();
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync("/api/roles")).StatusCode);

        await RemoveRolesFromUsersAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await _client.GetAsync("/api/roles")).StatusCode);
    }

    private static string IssueToken(string signingKey, TimeSpan clockOffset)
    {
        var issuer = new JwtTokenIssuer(
            Options.Create(new JwtSettings { SigningKey = signingKey }),
            new OffsetTimeProvider(clockOffset));

        return issuer.IssueAccessToken(new User("admin", "unused") { Id = 1 }).Value;
    }

    private void SetToken(string token)
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task SignInAsync()
    {
        SetToken((await _client.LoginAsync("admin", "pass")).AccessToken);
    }

    private Task<int> RemoveRolesFromUsersAsync()
    {
        return _factory.QueryAsync(db => db.UserRoles.ExecuteDeleteAsync());
    }

    private Task<HttpResponseMessage> SendAsync(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);

        if (method is "POST" or "PUT")
        {
            request.Content = JsonContent.Create(new UpdateRoleRequest("CHANGED", "Changed", "0"));
        }

        return _client.SendAsync(request);
    }
}
