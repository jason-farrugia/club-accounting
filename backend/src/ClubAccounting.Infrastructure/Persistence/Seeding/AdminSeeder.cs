using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClubAccounting.Infrastructure.Persistence.Seeding;

internal sealed class AdminSeeder(IServiceScopeFactory scopes, IHostEnvironment environment,
    IConfiguration configuration, ILogger<AdminSeeder> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ClubAccountingDbContext>();
        const string username = "admin";
        if (await db.Users.AnyAsync(x => x.Username == username, cancellationToken))
        {
            return;
        }

        var password = environment.IsDevelopment() ? "pass" : configuration["Admin:Password"];
        if (string.IsNullOrEmpty(password))
        {
            logger.LogWarning("Admin:Password is not configured; skipping admin creation.");
            return;
        }

        var user = new User { Username = username, PasswordHash = string.Empty };
        user.PasswordHash = scope.ServiceProvider.GetRequiredService<IPasswordService>().Hash(user, password);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Another instance may have seeded the same database between the check and insert.
            if (!await db.Users.AsNoTracking().AnyAsync(x => x.Username == username, cancellationToken))
            {
                throw;
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
