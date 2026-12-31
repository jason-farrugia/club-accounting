using System.Net;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Domain.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClubAccounting.Api.Tests.Persistence;

public sealed class AdminSeedingTests : IDisposable
{
    private readonly SqliteConnection _database = ApiFactory.OpenConnection();

    public void Dispose()
    {
        _database.Dispose();
    }

    [Fact]
    public async Task Development_seeds_one_admin_with_the_default_password()
    {
        using var factory = Start("Development");

        Assert.Equal("admin", (await SingleUserAsync(factory)).Username);
        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync(factory, "pass"));
    }

    [Fact]
    public async Task Development_ignores_a_configured_password()
    {
        using var factory = Start("Development", "configured-password");

        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync(factory, "pass"));
        Assert.Equal(HttpStatusCode.Forbidden, await LoginStatusAsync(factory, "configured-password"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Production_without_a_password_seeds_no_admin_and_warns(string adminPassword)
    {
        using var factory = Start("Production", adminPassword);

        Assert.False(await factory.QueryAsync(db => db.Users.AnyAsync()));
        Assert.Contains(
            factory.Logs.Entries,
            entry => entry.Level == LogLevel.Warning && entry.Message.Contains("Admin:Password"));
        Assert.Equal(HttpStatusCode.Forbidden, await LoginStatusAsync(factory, "pass"));
    }

    [Fact]
    public async Task Production_seeds_the_configured_password_only()
    {
        using var factory = Start("Production", "configured-password");

        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync(factory, "configured-password"));
        Assert.Equal(HttpStatusCode.Forbidden, await LoginStatusAsync(factory, "pass"));
    }

    [Theory]
    [InlineData("first-password")]
    [InlineData("second-password")]
    public async Task A_restart_keeps_the_one_admin_and_its_password(string passwordAfterRestart)
    {
        string originalHash;
        using (var first = Start("Production", "first-password"))
        {
            originalHash = (await SingleUserAsync(first)).PasswordHash;
        }

        using var restarted = Start("Production", passwordAfterRestart);

        Assert.Equal(originalHash, (await SingleUserAsync(restarted)).PasswordHash);
        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync(restarted, "first-password"));
    }

    private static Task<User> SingleUserAsync(ApiFactory factory)
    {
        return factory.QueryAsync(db => db.Users.SingleAsync());
    }

    private static async Task<HttpStatusCode> LoginStatusAsync(ApiFactory factory, string password)
    {
        using var client = factory.CreateClient();

        return (await client.PostLoginAsync("admin", password)).StatusCode;
    }

    private ApiFactory Start(string environment, string adminPassword = "")
    {
        var factory = new ApiFactory(environment, adminPassword: adminPassword, connection: _database);
        factory.CreateClient().Dispose();

        return factory;
    }
}
