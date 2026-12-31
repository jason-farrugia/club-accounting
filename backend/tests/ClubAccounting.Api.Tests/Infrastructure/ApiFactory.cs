using System.Security.Cryptography;
using ClubAccounting.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClubAccounting.Api.Tests.Infrastructure;

/// <summary>
/// Runs the API against SQLite. Factories that share a connection behave like restarts on one database.
/// </summary>
internal sealed class ApiFactory : WebApplicationFactory<Program>
{
    public static readonly string SigningKey = NewSigningKey();

    private readonly SqliteConnection _connection;
    private readonly bool _ownsConnection;
    private readonly IInterceptor? _interceptor;

    public ApiFactory(
        string environment = "Development",
        string? signingKey = null,
        string adminPassword = "",
        SqliteConnection? connection = null,
        IInterceptor? interceptor = null)
    {
        _interceptor = interceptor;
        EnvironmentName = environment;
        ConfiguredSigningKey = signingKey ?? SigningKey;
        AdminPassword = adminPassword;
        _ownsConnection = connection is null;
        _connection = connection ?? OpenConnection();
    }

    public string EnvironmentName { get; }

    public string ConfiguredSigningKey { get; }

    public string AdminPassword { get; }

    public CapturingLoggerProvider Logs { get; } = new();

    public static string NewSigningKey()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }

    public static SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        CreateSchema(connection);

        return connection;
    }

    public async Task<T> QueryAsync<T>(Func<ClubAccountingDbContext, Task<T>> query)
    {
        await using var scope = Services.CreateAsyncScope();

        return await query(scope.ServiceProvider.GetRequiredService<ClubAccountingDbContext>());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentName);

        // Always set, so that a developer's user secrets or environment variables do not affect the tests.
        builder.UseSetting("ConnectionStrings:ClubAccounting", "Server=unused");
        builder.UseSetting("Jwt:SigningKey", ConfiguredSigningKey);
        builder.UseSetting("Admin:Password", AdminPassword);

        builder.ConfigureLogging(logging => logging.AddProvider(Logs));
        builder.ConfigureTestServices(services =>
        {
            var sqlServerOptions = services
                .Where(service => service.ServiceType == typeof(DbContextOptions<ClubAccountingDbContext>)
                    || service.ServiceType == typeof(IDbContextOptionsConfiguration<ClubAccountingDbContext>))
                .ToList();

            foreach (var service in sqlServerOptions)
            {
                services.Remove(service);
            }

            services.AddDbContext<ClubAccountingDbContext>(options =>
            {
                UseSqlite(options, _connection);

                if (_interceptor is not null)
                {
                    options.AddInterceptors(_interceptor);
                }
            });
            services.AddSingleton<Microsoft.AspNetCore.Hosting.IStartupFilter, ProtectedEndpointStartupFilter>();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && _ownsConnection)
        {
            _connection.Dispose();
        }
    }

    private static void UseSqlite(DbContextOptionsBuilder options, SqliteConnection connection)
    {
        options.UseSqlite(connection).ReplaceService<IModelCustomizer, SqliteRowVersionModelCustomizer>();
    }

    private static void CreateSchema(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<ClubAccountingDbContext>();
        UseSqlite(options, connection);

        using var dbContext = new ClubAccountingDbContext(options.Options, new AuditingInterceptor(TimeProvider.System));
        dbContext.Database.EnsureCreated();
    }
}
