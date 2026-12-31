using ClubAccounting.Api.Authentication;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace ClubAccounting.Api.Authorization;

/// <summary>Reads the user's roles on each request, so a change takes effect without a new sign-in.</summary>
public class AdministratorOrDepartmentAccountantHandler(GetSignedInUserHandler signedInUser)
    : AuthorizationHandler<AdministratorOrDepartmentAccountantRequirement>
{
    private static readonly string[] AllowedRoles = [Role.AdministratorCode, Role.DepartmentAccountantCode];

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AdministratorOrDepartmentAccountantRequirement requirement)
    {
        if (context.User.GetUserId() is not { } userId)
        {
            return;
        }

        var user = await signedInUser.HandleAsync(userId, CancellationToken.None);

        if (user?.Roles.Intersect(AllowedRoles, StringComparer.OrdinalIgnoreCase).Any() == true)
        {
            context.Succeed(requirement);
        }
    }
}
