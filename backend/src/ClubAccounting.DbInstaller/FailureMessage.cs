using Microsoft.Data.SqlClient;

namespace ClubAccounting.DbInstaller;

internal static class FailureMessage
{
    public static string For(Exception exception)
    {
        // EF Core wraps transient SQL errors, such as an unreachable server, in another exception.
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException)
            {
                return $"SQL Server reported an error: {current.Message}";
            }
        }

        // Other messages may quote configuration values or file content, so only the type is shown.
        return $"The database could not be installed ({exception.GetType().Name}).";
    }
}
