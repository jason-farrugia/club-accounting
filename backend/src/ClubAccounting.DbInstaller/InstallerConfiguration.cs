using Microsoft.Extensions.Configuration;

namespace ClubAccounting.DbInstaller;

internal static class InstallerConfiguration
{
    // Later sources win. User secrets are added here because the generic host only reads them in Development.
    public static IConfiguration Build() => new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: true)
        .AddUserSecrets<Program>(optional: true)
        .AddEnvironmentVariables()
        .Build();
}
