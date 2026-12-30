using ClubAccounting.Application.Authentication;
using ClubAccounting.Infrastructure.Authentication;
using ClubAccounting.Infrastructure.Persistence;
using ClubAccounting.Infrastructure.Persistence.Repositories;
using ClubAccounting.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClubAccounting.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ClubAccountingDbContext>(options =>
        {
            var connection = configuration.GetConnectionString("ClubAccounting");
            if (string.IsNullOrWhiteSpace(connection) && !EF.IsDesignTime)
            {
                throw new InvalidOperationException("ConnectionStrings:ClubAccounting is required.");
            }
            options.UseSqlServer(connection);
        });
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddScoped<IUserLookup, UserLookup>();
        services.AddScoped<IRefreshTokenStore, RefreshTokenStore>();
        services.AddHostedService<AdminSeeder>();
        return services;
    }
}
