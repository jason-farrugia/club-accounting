using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ClubAccounting.DbInstaller;

internal sealed record TargetDatabase(string ConnectionString, string Server, string Database)
{
    private const string Setting = "ConnectionStrings:ClubAccounting";

    public static bool TryRead(
        IConfiguration configuration,
        [NotNullWhen(true)] out TargetDatabase? target,
        [NotNullWhen(false)] out string? error)
    {
        target = null;
        var connectionString = configuration[Setting];
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            error = $"{Setting} is missing or empty.";
            return false;
        }

        SqlConnectionStringBuilder builder;
        try
        {
            builder = new SqlConnectionStringBuilder(connectionString);
        }
        catch (Exception)
        {
            // The parser's message can quote parts of the value, so it is not reported.
            error = $"{Setting} is not a valid SQL Server connection string.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(builder.InitialCatalog))
        {
            error = $"{Setting} names no database. Add Database=<name>.";
            return false;
        }

        error = null;
        target = new TargetDatabase(connectionString, builder.DataSource, builder.InitialCatalog);
        return true;
    }
}
