using System.Net;
using System.Net.Http.Headers;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using ClubAccounting.Infrastructure.Authentication;
using Microsoft.Extensions.Options;

namespace ClubAccounting.Api.Tests.Authentication;

public sealed class ProtectedEndpointTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public ProtectedEndpointTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task No_token_gets_401()
    {
        var response = await _client.GetAsync(ProtectedEndpointStartupFilter.Path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Token_from_login_is_accepted()
    {
        var login = await _client.LoginAsync("admin", "pass");

        var response = await GetAsync(login.AccessToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("admin", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Token_from_login_is_accepted_with_the_temporary_development_key()
    {
        using var factory = new ApiFactory(signingKey: string.Empty);
        using var client = factory.CreateClient();
        var login = await client.LoginAsync("admin", "pass");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);

        var response = await client.GetAsync(ProtectedEndpointStartupFilter.Path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Expired_token_gets_401()
    {
        // The default lifetime is 15 minutes, so this token expired a few seconds ago.
        var token = IssueToken(ApiFactory.SigningKey, TimeSpan.FromMinutes(-15) - TimeSpan.FromSeconds(5));

        var response = await GetAsync(token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Token_signed_with_another_key_gets_401()
    {
        var token = IssueToken(ApiFactory.NewSigningKey(), TimeSpan.Zero);

        var response = await GetAsync(token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Altered_token_gets_401(int part)
    {
        var parts = (await _client.LoginAsync("admin", "pass")).AccessToken.Split('.');
        var characters = parts[part].ToCharArray();
        var middle = characters.Length / 2;
        characters[middle] = characters[middle] == 'A' ? 'B' : 'A';
        parts[part] = new string(characters);

        var response = await GetAsync(string.Join('.', parts));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static string IssueToken(string signingKey, TimeSpan clockOffset)
    {
        var issuer = new JwtTokenIssuer(
            Options.Create(new JwtSettings { SigningKey = signingKey }),
            new OffsetTimeProvider(clockOffset));

        return issuer.IssueAccessToken(new User("admin", "unused") { Id = 1 }).Value;
    }

    private Task<HttpResponseMessage> GetAsync(string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, ProtectedEndpointStartupFilter.Path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return _client.SendAsync(request);
    }
}
