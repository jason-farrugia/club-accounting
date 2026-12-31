using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Roles;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClubAccounting.Infrastructure.Persistence;

/// <summary>
/// Makes sure on startup that the ADMIN and DEPTACC roles and the admin account exist and that the account holds
/// the ADMIN role. An existing role or account is never changed.
/// </summary>
public class AdminSeeder(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<AdminSeeder> logger,
    bool isDevelopment) : IHostedService
{
    private const string AdministratorDescription = "Administrator";
    private const string DepartmentAccountantDescription = "Department Accountant";
    private const string DevelopmentPassword = "pass";
    private const string PasswordKey = "Admin:Password";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await EnsureRoleAsync(Role.AdministratorCode, AdministratorDescription, cancellationToken);
        await EnsureRoleAsync(Role.DepartmentAccountantCode, DepartmentAccountantDescription, cancellationToken);
        await EnsureAdminAsync(cancellationToken);
        await EnsureAssignmentAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private Task EnsureRoleAsync(string code, string description, CancellationToken cancellationToken)
    {
        return EnsureAsync(
            async services => await services.GetRequiredService<IRoleRepository>()
                .FindByCodeAsync(code, cancellationToken) is not null,
            services => services.GetRequiredService<IRoleRepository>()
                .AddAsync(new Role(code, description), cancellationToken));
    }

    private Task EnsureAdminAsync(CancellationToken cancellationToken)
    {
        return EnsureAsync(
            async services => await services.GetRequiredService<IUserRepository>()
                .FindByUsernameAsync(User.AdministratorUsername, cancellationToken) is not null,
            async services =>
            {
                var password = isDevelopment ? DevelopmentPassword : configuration[PasswordKey];

                if (string.IsNullOrWhiteSpace(password))
                {
                    logger.LogWarning("No admin account was created because {Setting} is not configured.", PasswordKey);
                    return;
                }

                var passwordHasher = services.GetRequiredService<IPasswordHasher>();

                await services.GetRequiredService<IUserRepository>()
                    .AddAsync(new User(User.AdministratorUsername, passwordHasher.Hash(password)), cancellationToken);
            });
    }

    private async Task EnsureAssignmentAsync(CancellationToken cancellationToken)
    {
        long userId;
        long roleId;

        await using (var scope = scopeFactory.CreateAsyncScope())
        {
            var user = await scope.ServiceProvider.GetRequiredService<IUserRepository>()
                .FindByUsernameAsync(User.AdministratorUsername, cancellationToken);

            if (user is null)
            {
                return;
            }

            var role = await scope.ServiceProvider.GetRequiredService<IRoleRepository>()
                .FindByCodeAsync(Role.AdministratorCode, cancellationToken);

            userId = user.Id;
            roleId = role!.Id;
        }

        await EnsureAsync(
            services => services.GetRequiredService<IRoleRepository>()
                .IsAssignedToUserAsync(userId, roleId, cancellationToken),
            services => services.GetRequiredService<IRoleRepository>()
                .AssignAsync(new UserRole(userId, roleId), cancellationToken));
    }

    /// <summary>Adds a record unless it exists, tolerating another instance that adds it at the same time.</summary>
    private async Task EnsureAsync(Func<IServiceProvider, Task<bool>> exists, Func<IServiceProvider, Task> add)
    {
        await using (var scope = scopeFactory.CreateAsyncScope())
        {
            if (await exists(scope.ServiceProvider))
            {
                return;
            }

            try
            {
                await add(scope.ServiceProvider);
                return;
            }
            catch (DbUpdateException)
            {
                // Read again below, in a new scope that does not hold the record that failed to save.
                await using var check = scopeFactory.CreateAsyncScope();

                if (!await exists(check.ServiceProvider))
                {
                    throw;
                }
            }
        }
    }
}
