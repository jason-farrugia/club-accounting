using ClubAccounting.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace ClubAccounting.Api.Tests.Persistence;

/// <summary>The migration is for SQL Server and cannot run on SQLite, so its operations are read.</summary>
public class AddUserMaintenanceMigrationTests
{
    private readonly IReadOnlyList<MigrationOperation> _operations = new _20261231162117_AddUserMaintenance().UpOperations;

    [Fact]
    public void Existing_users_become_active()
    {
        var column = Assert.Single(_operations.OfType<AddColumnOperation>(), column => column.Name == "IsActive");

        Assert.False(column.IsNullable);
        Assert.Equal(true, column.DefaultValue);
    }

    [Fact]
    public void Existing_users_need_no_name_or_email()
    {
        var columns = _operations.OfType<AddColumnOperation>().Where(column => column.Name != "IsActive").ToList();

        Assert.Equal(6, columns.Count);
        Assert.All(columns, column => Assert.True(column.IsNullable));
    }

    [Fact]
    public void The_unique_email_index_ignores_users_without_an_email()
    {
        var index = Assert.Single(
            _operations.OfType<CreateIndexOperation>(),
            index => index.Name == "IX_Users_NormalizedEmail");

        Assert.True(index.IsUnique);
        Assert.Equal("[NormalizedEmail] IS NOT NULL", index.Filter);
    }
}
