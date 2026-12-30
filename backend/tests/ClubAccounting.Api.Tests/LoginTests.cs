using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClubAccounting.Api.Tests;

public sealed class LoginTests
{
    [Fact]
    public async Task DevelopmentLoginIssuesFreshTokensAndStoresOnlyDigests()
    {
        using var database = new TestDatabase();
        using var factory = new ApiFactory(database);
        using var client = factory.CreateClient();
        var first = await client.LoginAsync();
        var second = await client.LoginAsync();
        using var context = database.Open();
        var user = Assert.Single(context.Users);
        Assert.NotEqual("pass", user.PasswordHash);
        var tokens = context.RefreshTokens.OrderBy(x => x.Id).ToArray();
        Assert.Equal(2, tokens.Length);
        Assert.NotEqual(first.GetProperty("refreshToken").GetString(), second.GetProperty("refreshToken").GetString());
        foreach (var (response, stored) in new[] { first, second }.Zip(tokens))
        {
            var jwt = new JsonWebToken(response.GetProperty("accessToken").GetString()!);
            Assert.True(jwt.IsSigned);
            Assert.Equal("HS256", jwt.Alg);
            Assert.Equal(user.Id.ToString(CultureInfo.InvariantCulture), jwt.Subject);
            Assert.Equal(user.Username, jwt.GetClaim("name").Value);
            Assert.Equal(TimeSpan.FromMinutes(15), jwt.ValidTo - jwt.IssuedAt);
            Assert.Equal(900, response.GetProperty("expiresIn").GetInt32());
            var refresh = response.GetProperty("refreshToken").GetString()!;
            Assert.Equal(32, Base64UrlEncoder.DecodeBytes(refresh).Length);
            Assert.Equal(user.Id, stored.UserId);
            Assert.Equal(SHA256.HashData(Encoding.UTF8.GetBytes(refresh)), stored.TokenHash);
            Assert.InRange(stored.ExpiresAt, jwt.IssuedAt.AddDays(30), jwt.IssuedAt.AddDays(30).AddSeconds(1));
            Assert.True(stored.ExpiresAt > DateTime.UtcNow);
        }
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"username\":\"admin\"}")]
    [InlineData("{\"password\":\"pass\"}")]
    [InlineData("{\"username\":null,\"password\":\"pass\"}")]
    [InlineData("{\"username\":\"admin\",\"password\":null}")]
    [InlineData("{\"username\":\"\",\"password\":\"pass\"}")]
    [InlineData("{\"username\":\"admin\",\"password\":\"\"}")]
    public async Task IncompleteInputReturnsBadRequest(string json)
    {
        using var database = new TestDatabase();
        using var factory = new ApiFactory(database);
        using var client = factory.CreateClient();
        using var response = await client.PostAsync("/api/auth/login", new StringContent(json, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.DoesNotContain("token", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        using var context = database.Open();
        Assert.Empty(context.RefreshTokens);
    }

    [Fact]
    public async Task InvalidCredentialsGiveIdenticalProblems()
    {
        using var database = new TestDatabase();
        using var factory = new ApiFactory(database);
        using var client = factory.CreateClient();
        async Task<byte[]> Reject(string username, string password)
        {
            using var response = await client.PostAsJsonAsync("/api/auth/login", new { username, password });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            return await response.Content.ReadAsByteArrayAsync();
        }

        var body = await Reject("admin", ApiFactory.NewSecret());
        Assert.Equal(body, await Reject("unknown", "pass"));
        var problem = JsonSerializer.Deserialize<JsonElement>(body);
        Assert.Equal("Invalid username or password.", problem.GetProperty("title").GetString());
        Assert.Equal(403, problem.GetProperty("status").GetInt32());
        Assert.DoesNotContain("token", problem.GetRawText(), StringComparison.OrdinalIgnoreCase);
        using var context = database.Open();
        Assert.Empty(context.RefreshTokens);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeploymentUsesConfiguredKeyAndOriginalPassword(bool explicitlyUseDevelopmentPassword)
    {
        using var database = new TestDatabase();
        var key = ApiFactory.NewSecret();
        var password = explicitlyUseDevelopmentPassword ? "pass" : ApiFactory.NewSecret();
        using (var factory = new ApiFactory(database, "Production", key, password))
        {
            using var client = factory.CreateClient();
            if (!explicitlyUseDevelopmentPassword)
            {
                using var rejected = await client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password = "pass" });
                Assert.Equal(HttpStatusCode.Forbidden, rejected.StatusCode);
            }
            var result = await client.LoginAsync(password);
            var validation = await new JsonWebTokenHandler().ValidateTokenAsync(result.GetProperty("accessToken").GetString(),
                new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(key)),
                    ValidAudience = "ClubAccounting.Client",
                    ValidIssuer = "ClubAccounting.Api"
                });
            Assert.True(validation.IsValid);
        }
        using var restarted = new ApiFactory(database, "Production", key, ApiFactory.NewSecret());
        using var second = restarted.CreateClient();
        await second.LoginAsync(password);
    }
}
