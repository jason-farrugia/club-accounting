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
    public async Task An_empty_database_gets_both_roles_and_the_admin_holds_ADMIN()
    {
        using var factory = Start("Development");

        await AssertSeededRolesAsync(factory);
    }

    [Fact]
    public async Task Without_an_admin_password_the_roles_are_still_created()
    {
        using var factory = Start("Production");

        Assert.Equal(
            ["Administrator", "Department Accountant"],
            await factory.QueryAsync(db => db.Roles.OrderBy(role => role.Code).Select(role => role.Description).ToListAsync()));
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

        await AssertSeededRolesAsync(restarted);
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
                foreach (var role in await db.Roles.ToListAsync())
                {
                    role.SetDescription($"Edited {role.Code}");
                }

                return await db.SaveChangesAsync();
            });
        }

        using var restarted = Start("Development");

        await AssertSeededRolesAsync(restarted);
        Assert.Equal(
            ["Edited ADMIN", "Edited DEPTACC"],
            await restarted.QueryAsync(db => db.Roles.OrderBy(role => role.Code).Select(role => role.Description).ToListAsync()));
    }

    [Fact]
    public async Task An_existing_database_without_DEPTACC_gets_it()
    {
        using (var first = Start("Development"))
        {
            await first.QueryAsync(db => db.Roles.Where(role => role.NormalizedCode == "DEPTACC").ExecuteDeleteAsync());
        }

        using var restarted = Start("Development");

        await AssertSeededRolesAsync(restarted);
    }

    [Fact]
    public async Task An_existing_deptacc_role_in_lower_case_is_left_as_is()
    {
        using (var first = Start("Development"))
        {
            await first.QueryAsync(async db =>
            {
                var role = await db.Roles.SingleAsync(stored => stored.NormalizedCode == "DEPTACC");
                role.SetCode("deptacc");
                role.SetDescription("Own");
                return await db.SaveChangesAsync();
            });
        }

        using var restarted = Start("Development");

        var kept = await restarted.QueryAsync(db => db.Roles.SingleAsync(role => role.NormalizedCode == "DEPTACC"));
        Assert.Equal(("deptacc", "Own"), (kept.Code, kept.Description));
        Assert.Equal(2, await restarted.QueryAsync(db => db.Roles.CountAsync()));
    }

    [Fact]
    public async Task Another_instance_seeding_at_the_same_time_does_not_fail_startup()
    {
        var competitor = new CompetingSeederInterceptor(_database);

        using var factory = new ApiFactory(connection: _database, interceptor: competitor);
        factory.CreateClient().Dispose();

        Assert.Equal(3, competitor.Inserted);
        await AssertSeededRolesAsync(factory);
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

    private static async Task AssertSeededRolesAsync(ApiFactory factory)
    {
        var user = await SingleUserAsync(factory);
        var roles = await factory.QueryAsync(db => db.Roles.OrderBy(role => role.Code).ToListAsync());
        var assignment = await factory.QueryAsync(db => db.UserRoles.SingleAsync());

        Assert.Equal(["ADMIN", "DEPTACC"], roles.Select(role => role.Code));
        var role = roles[0];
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
