using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ClubAccounting.Api.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ClubAccounting.Api.Tests.Authentication;

public sealed class LoginTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public LoginTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("Admin")]
    public async Task Valid_credentials_return_tokens(string username)
    {
        var response = await _client.PostLoginAsync(username, "pass");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.NotEmpty(body.GetProperty("accessToken").GetString()!);
        Assert.NotEmpty(body.GetProperty("refreshToken").GetString()!);
        Assert.Equal(900, body.GetProperty("expiresIn").GetInt32());
    }

    [Fact]
    public async Task A_tampered_token_in_the_login_request_is_ignored()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not.a.token");

        var response = await _client.PostLoginAsync("admin", "pass");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Access_token_carries_id_username_and_expiry()
    {
        var login = await _client.LoginAsync("Admin", "pass");

        var token = new JsonWebToken(login.AccessToken);
        var userId = await _factory.QueryAsync(db => db.Users.Select(user => user.Id).SingleAsync());
        Assert.Equal(userId.ToString(), token.Subject);
        Assert.Equal("admin", token.GetClaim(JwtRegisteredClaimNames.UniqueName).Value);
        Assert.Equal(TimeSpan.FromSeconds(login.ExpiresIn), token.ValidTo - token.IssuedAt);
    }

    [Fact]
    public async Task Each_login_issues_a_new_refresh_token()
    {
        var first = await _client.LoginAsync("admin", "pass");
        var second = await _client.LoginAsync("admin", "pass");

        Assert.NotEqual(first.RefreshToken, second.RefreshToken);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_username_get_the_same_403()
    {
        var wrongPassword = await _client.PostLoginAsync("admin", "Pass");
        var unknownUser = await _client.PostLoginAsync("nobody", "pass");

        Assert.Equal(HttpStatusCode.Forbidden, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unknownUser.StatusCode);
        Assert.Equal("application/problem+json", wrongPassword.Content.Headers.ContentType!.MediaType);
        var body = await wrongPassword.Content.ReadAsByteArrayAsync();
        Assert.Equal(body, await unknownUser.Content.ReadAsByteArrayAsync());

        var problem = JsonDocument.Parse(body).RootElement;
        Assert.Equal("Invalid username or password.", problem.GetProperty("title").GetString());
        Assert.False(problem.TryGetProperty("traceId", out _));
        Assert.False(problem.TryGetProperty("accessToken", out _));
        Assert.False(problem.TryGetProperty("refreshToken", out _));
    }

    [Theory]
    [InlineData("""{ "password": "pass" }""")]
    [InlineData("""{ "username": "admin" }""")]
    [InlineData("""{ "username": "", "password": "pass" }""")]
    [InlineData("""{ "username": "admin", "password": "" }""")]
    [InlineData("""{ "username": "  ", "password": "pass" }""")]
    [InlineData("""{ "username": "admin", "password": "  " }""")]
    [InlineData("""{ "username": "admin", """)]
    [InlineData("null")]
    [InlineData("")]
    public async Task Missing_empty_or_invalid_input_gets_400(string json)
    {
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync(LoginClient.Url, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.DoesNotContain("accessToken", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Database_holds_neither_the_password_nor_the_refresh_token()
    {
        var login = await _client.LoginAsync("admin", "pass");

        var user = await _factory.QueryAsync(db => db.Users.SingleAsync());
        var stored = await _factory.QueryAsync(db => db.RefreshTokens.SingleAsync());
        Assert.DoesNotContain("pass", new[] { user.PasswordHash, stored.TokenHash });
        Assert.NotEqual(login.RefreshToken, stored.TokenHash);
        Assert.Equal(user.Id, stored.UserId);
        Assert.InRange(stored.ExpiresAt, DateTime.UtcNow.AddDays(6), DateTime.UtcNow.AddDays(8));
    }
}
