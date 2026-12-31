using ClubAccounting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.DbInstaller;

internal static class DatabaseMigrator
{
    /// <summary>Creates the database if needed and applies pending migrations.</summary>
    /// <returns><c>true</c> if migrations were applied; <c>false</c> if the database was up to date.</returns>
    public static async Task<bool> MigrateAsync(string connectionString)
    {
        var options = new DbContextOptionsBuilder<ClubAccountingDbContext>()
            .UseSqlServer(connectionString)
            .Options;
        await using var context = new ClubAccountingDbContext(options, new AuditingInterceptor(TimeProvider.System));

        var pending = await context.Database.GetPendingMigrationsAsync();
        if (!pending.Any())
        {
            return false;
        }

        await context.Database.MigrateAsync();
        return true;
    }
}
