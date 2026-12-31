using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Departments;
using ClubAccounting.Application.Roles;
using ClubAccounting.Application.Users;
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
        services.AddScoped<DepartmentAccess>();
        services.AddScoped<ListDepartmentsHandler>();
        services.AddScoped<GetDepartmentHandler>();
        services.AddScoped<CreateDepartmentHandler>();
        services.AddScoped<UpdateDepartmentHandler>();
        services.AddScoped<DeleteDepartmentHandler>();
        services.AddScoped<IsUserActiveHandler>();
        services.AddScoped<ListUsersHandler>();
        services.AddScoped<GetUserHandler>();
        services.AddScoped<CreateUserHandler>();
        services.AddScoped<UpdateUserHandler>();
        services.AddScoped<DeactivateUserHandler>();
        services.AddScoped<ReactivateUserHandler>();
        services.AddScoped<GetUserPhotoHandler>();
        services.AddScoped<SetUserPhotoHandler>();
        services.AddScoped<RemoveUserPhotoHandler>();

        return services;
    }
}
