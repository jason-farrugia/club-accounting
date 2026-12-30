using System.Security.Cryptography;
using ClubAccounting.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace ClubAccounting.Api.Tests;

internal sealed class ApiFactory(TestDatabase database, string environment = "Development",
    string? key = null, string? password = null) : WebApplicationFactory<Program>
{
    public CapturingLoggerProvider Logs { get; } = new();
    public static string NewSecret() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.ConfigureLogging(logging => logging.AddProvider(Logs));
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:SigningKey"] = key,
            ["Admin:Password"] = password,
            ["ConnectionStrings:ClubAccounting"] = null
        }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<ClubAccountingDbContext>>();
            services.RemoveAll<DbContextOptions<ClubAccountingDbContext>>();
            services.RemoveAll<ClubAccountingDbContext>();
            services.AddControllers().AddApplicationPart(typeof(CallerController).Assembly);
            services.AddDbContext<ClubAccountingDbContext>(options => options.UseSqlite(database.Connection));
        });
    }
}
