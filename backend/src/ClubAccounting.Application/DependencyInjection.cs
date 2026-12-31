using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Roles;
using Microsoft.Extensions.DependencyInjection;

namespace ClubAccounting.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<LoginHandler>();
        services.AddScoped<GetSignedInUserHandler>();
        services.AddScoped<ListRolesHandler>();
        services.AddScoped<GetRoleHandler>();
        services.AddScoped<CreateRoleHandler>();
        services.AddScoped<UpdateRoleHandler>();
        services.AddScoped<DeleteRoleHandler>();

        return services;
    }
}
