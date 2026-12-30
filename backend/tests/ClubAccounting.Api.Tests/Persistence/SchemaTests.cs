using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Domain.Entities;
using ClubAccounting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Api.Tests.Persistence;

public class SchemaTests
{
    [Fact]
    public async Task A_username_differing_only_in_case_is_rejected()
    {
        using var factory = new ApiFactory();

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.QueryAsync(db =>
        {
            db.Users.Add(new User("ADMIN", "hash"));

            return db.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task Timestamps_are_set_when_saving()
    {
        using var factory = new ApiFactory();

        var user = await factory.QueryAsync(db => db.Users.SingleAsync());

        Assert.InRange(user.CreatedAt, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow);
        Assert.Equal(user.CreatedAt, user.UpdatedAt);
    }

    [Fact]
    public void The_migrations_match_the_sql_server_model()
    {
        var options = new DbContextOptionsBuilder<ClubAccountingDbContext>().UseSqlServer("Server=unused").Options;

        using var dbContext = new ClubAccountingDbContext(options, new AuditingInterceptor(TimeProvider.System));

        Assert.NotEmpty(dbContext.Database.GetMigrations());
        Assert.False(dbContext.Database.HasPendingModelChanges());
    }
}
