using ClubAccounting.Api.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace ClubAccounting.Api.Authentication;

public static class AuthenticationRegistration
{
    /// <summary>Every endpoint requires a valid access token unless it is marked anonymous.</summary>
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.ConfigureOptions<JwtBearerSetup>();
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(
                AuthorizationPolicies.Administrator,
                policy => policy.RequireAuthenticatedUser().AddRequirements(new AdministratorRequirement()))
            .AddPolicy(
                AuthorizationPolicies.AdministratorOrDepartmentAccountant,
                policy => policy.RequireAuthenticatedUser()
                    .AddRequirements(new AdministratorOrDepartmentAccountantRequirement()))
            .AddPolicy(
                AuthorizationPolicies.AdministratorOrSelf,
                policy => policy.RequireAuthenticatedUser().AddRequirements(new AdministratorOrSelfRequirement()));
        services.AddScoped<IAuthorizationHandler, AdministratorHandler>();
        services.AddScoped<IAuthorizationHandler, AdministratorOrSelfHandler>();
        services.AddScoped<IAuthorizationHandler, AdministratorOrDepartmentAccountantHandler>();

        return services;
    }
}
