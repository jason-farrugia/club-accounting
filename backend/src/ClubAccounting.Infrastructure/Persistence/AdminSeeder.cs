using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClubAccounting.Infrastructure.Persistence;

/// <summary>Creates the admin account on startup when it does not exist. An existing one is never changed.</summary>
public class AdminSeeder(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<AdminSeeder> logger,
    bool isDevelopment) : IHostedService
{
    private const string Username = "admin";
    private const string DevelopmentPassword = "pass";
    private const string PasswordKey = "Admin:Password";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        if (await users.FindByUsernameAsync(Username, cancellationToken) is not null)
        {
            return;
        }

        var password = isDevelopment ? DevelopmentPassword : configuration[PasswordKey];

        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("No admin account was created because {Setting} is not configured.", PasswordKey);
            return;
        }

        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        try
        {
            await users.AddAsync(new User(Username, passwordHasher.Hash(password)), cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Another instance may have seeded first and won the unique index.
            if (await users.FindByUsernameAsync(Username, cancellationToken) is null)
            {
                throw;
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
