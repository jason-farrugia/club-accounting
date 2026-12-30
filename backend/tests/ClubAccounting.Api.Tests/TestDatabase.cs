using ClubAccounting.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Api.Tests;

internal sealed class TestDatabase : IDisposable
{
    public SqliteConnection Connection { get; } = new(new SqliteConnectionStringBuilder
    {
        DataSource = ":memory:",
        ForeignKeys = true
    }.ToString());

    public TestDatabase()
    {
        Connection.Open();
        using var context = Open();
        context.Database.EnsureCreated();
    }

    public ClubAccountingDbContext Open() => new(new DbContextOptionsBuilder<ClubAccountingDbContext>()
        .UseSqlite(Connection).Options);

    public void Dispose() => Connection.Dispose();
}
