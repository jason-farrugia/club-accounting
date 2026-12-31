using ClubAccounting.Domain.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ClubAccounting.Api.Tests.Infrastructure;

/// <summary>
/// Acts as a second instance: inserts the ADMIN role, and later the assignment, just before the seeder saves it.
/// </summary>
internal sealed class CompetingSeederInterceptor(SqliteConnection connection) : SaveChangesInterceptor
{
    public int Inserted { get; private set; }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        foreach (var entry in eventData.Context!.ChangeTracker.Entries().ToList())
        {
            if (entry.State != EntityState.Added)
            {
                continue;
            }

            if (entry.Entity is Role role)
            {
                await InsertAsync(
                    "INSERT INTO Roles (Code, NormalizedCode, Description, NormalizedDescription, CreatedAt, UpdatedAt) "
                    + "VALUES (@first, @first, @second, @second, @now, @now)",
                    role.Code,
                    role.Description);
            }
            else if (entry.Entity is UserRole userRole)
            {
                await InsertAsync(
                    "INSERT INTO UserRoles (UserId, RoleId, CreatedAt, UpdatedAt) VALUES (@first, @second, @now, @now)",
                    userRole.UserId,
                    userRole.RoleId);
            }
        }

        return result;
    }

    private async Task InsertAsync(string sql, object first, object second)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("@first", first);
        command.Parameters.AddWithValue("@second", second);
        command.Parameters.AddWithValue("@now", DateTime.UtcNow);
        await command.ExecuteNonQueryAsync();
        Inserted++;
    }
}
