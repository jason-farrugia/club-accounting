using ClubAccounting.Domain.Entities;
using ClubAccounting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClubAccounting.Api.Tests;

public sealed class PersistenceTests
{
    [Fact]
    public async Task SavesLinkedRecordsAndEnforcesUniqueNamesAndForeignKeys()
    {
        using var database = new TestDatabase();
        using var factory = new ApiFactory(database);
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ClubAccountingDbContext>();
        var start = DateTime.UtcNow;
        var user = new User { Username = "member", PasswordHash = Guid.NewGuid().ToString() };
        context.Add(user);
        await context.SaveChangesAsync();
        Assert.True(user.Id > 0);
        var token = new RefreshToken { UserId = user.Id, TokenHash = new byte[32], ExpiresAt = start.AddDays(1) };
        context.Add(token);
        await context.SaveChangesAsync();
        Assert.True(token.Id > 0);
        context.ChangeTracker.Clear();
        var saved = await context.Users.SingleAsync(x => x.Id == user.Id);
        Assert.Equal(DateTimeKind.Utc, saved.CreatedAt.Kind);
        Assert.InRange(saved.CreatedAt, start, DateTime.UtcNow);
        Assert.Equal(saved.CreatedAt, saved.UpdatedAt);
        context.Add(new User { Username = saved.Username, PasswordHash = saved.PasswordHash });
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        context.ChangeTracker.Clear();
        context.Add(new RefreshToken { UserId = -1, TokenHash = token.TokenHash, ExpiresAt = token.ExpiresAt });
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }
}
