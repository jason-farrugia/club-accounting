using ClubAccounting.DbInstaller;

try
{
    var configuration = InstallerConfiguration.Build();
    if (!TargetDatabase.TryRead(configuration, out var target, out var error))
    {
        Console.Error.WriteLine(error);
        return 1;
    }

    Console.WriteLine($"Server: {target.Server}");
    Console.WriteLine($"Database: {target.Database}");

    var applied = await DatabaseMigrator.MigrateAsync(target.ConnectionString);
    Console.WriteLine(applied ? "Migrations applied." : "The database is already up to date.");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine(FailureMessage.For(exception));
    return 1;
}
