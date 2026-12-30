using ClubAccounting.Application.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace ClubAccounting.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<LoginHandler>();

        return services;
    }
}
