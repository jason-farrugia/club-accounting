using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Departments;
using ClubAccounting.Application.Roles;
using ClubAccounting.Application.Users;
using ClubAccounting.Infrastructure.Authentication;
using ClubAccounting.Infrastructure.Persistence;
using ClubAccounting.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ClubAccounting.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "ClubAccounting";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isDevelopment)
    {
        services.TryAddSingleton(TimeProvider.System);

        services.AddSingleton<AuditingInterceptor>();
        services.AddDbContext<ClubAccountingDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString(ConnectionStringName);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"The connection string ConnectionStrings:{ConnectionStringName} is not configured.");
            }

            options.UseSqlServer(connectionString);
        });
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserPhotoRepository, UserPhotoRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();

        services.AddSingleton<IPasswordHasher, PasswordHasherAdapter>();
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();

        services.AddSingleton<IConfigureOptions<JwtSettings>>(_ => new JwtSettingsSetup(configuration, isDevelopment));
        services.AddSingleton<IValidateOptions<JwtSettings>, JwtSettingsValidator>();
        services.AddOptions<JwtSettings>().ValidateOnStart();

        services.AddHostedService(provider => new AdminSeeder(
            provider.GetRequiredService<IServiceScopeFactory>(),
            configuration,
            provider.GetRequiredService<ILogger<AdminSeeder>>(),
            isDevelopment));

        return services;
    }
}
