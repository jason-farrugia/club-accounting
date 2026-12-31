using System.Net;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Domain.Entities;
using ClubAccounting.Infrastructure.Authentication;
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

    [Fact]
    public async Task An_empty_database_gets_one_role_held_by_the_admin()
    {
        using var factory = Start("Development");

        await AssertAdminHoldsTheOnlyRoleAsync(factory);
    }

    [Fact]
    public async Task Without_an_admin_password_the_role_is_still_created()
    {
        using var factory = Start("Production");

        Assert.Equal("Administrator", (await factory.QueryAsync(db => db.Roles.SingleAsync())).Description);
        Assert.False(await factory.QueryAsync(db => db.Users.AnyAsync()));
        Assert.False(await factory.QueryAsync(db => db.UserRoles.AnyAsync()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("another-password")]
    public async Task An_existing_admin_gets_the_role_and_keeps_the_password(string configuredPassword)
    {
        string originalHash;
        using (var first = Start("Production", "first-password"))
        {
            originalHash = (await SingleUserAsync(first)).PasswordHash;

            // As a database from before roles existed, after its migration.
            await first.QueryAsync(async db =>
            {
                await db.UserRoles.ExecuteDeleteAsync();
                return await db.Roles.ExecuteDeleteAsync();
            });
        }

        using var restarted = Start("Production", configuredPassword);

        await AssertAdminHoldsTheOnlyRoleAsync(restarted);
        Assert.Equal(originalHash, (await SingleUserAsync(restarted)).PasswordHash);
        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync(restarted, "first-password"));
    }

    [Fact]
    public async Task A_restart_adds_nothing_and_keeps_an_edited_description()
    {
        using (var first = Start("Development"))
        {
            await first.QueryAsync(async db =>
            {
                (await db.Roles.SingleAsync()).SetDescription("Edited");
                return await db.SaveChangesAsync();
            });
        }

        using var restarted = Start("Development");

        await AssertAdminHoldsTheOnlyRoleAsync(restarted);
        Assert.Equal("Edited", (await restarted.QueryAsync(db => db.Roles.SingleAsync())).Description);
    }

    [Fact]
    public async Task Another_instance_seeding_at_the_same_time_does_not_fail_startup()
    {
        var competitor = new CompetingSeederInterceptor(_database);

        using var factory = new ApiFactory(connection: _database, interceptor: competitor);
        factory.CreateClient().Dispose();

        Assert.Equal(2, competitor.Inserted);
        await AssertAdminHoldsTheOnlyRoleAsync(factory);
    }

    [Fact]
    public async Task A_restart_keeps_the_edited_names_email_and_password_of_the_admin()
    {
        using (var first = Start("Production", "first-password"))
        {
            await first.QueryAsync(async db =>
            {
                var admin = await db.Users.SingleAsync();
                admin.SetName("Ada", "Admin");
                admin.SetEmail("ada@club.org");
                admin.SetPasswordHash(new PasswordHasherAdapter().Hash("Changed-1"));
                return await db.SaveChangesAsync();
            });
        }

        using var restarted = Start("Production", "first-password");

        var user = await SingleUserAsync(restarted);
        Assert.Equal(("Ada", "ada@club.org", true), (user.FirstName, user.Email, user.IsActive));
        Assert.Equal(HttpStatusCode.OK, await LoginStatusAsync(restarted, "Changed-1"));
    }

    private static async Task AssertAdminHoldsTheOnlyRoleAsync(ApiFactory factory)
    {
        var user = await SingleUserAsync(factory);
        var role = await factory.QueryAsync(db => db.Roles.SingleAsync());
        var assignment = await factory.QueryAsync(db => db.UserRoles.SingleAsync());

        Assert.Equal("ADMIN", role.Code);
        Assert.Equal((user.Id, role.Id), (assignment.UserId, assignment.RoleId));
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
