using ClubAccounting.Api.Authentication;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace ClubAccounting.Api.Authorization;

/// <summary>Reads the user's roles on each request, so a change takes effect without a new sign-in.</summary>
public class AdministratorHandler(GetSignedInUserHandler signedInUser)
    : AuthorizationHandler<AdministratorRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AdministratorRequirement requirement)
    {
        if (context.User.GetUserId() is not { } userId)
        {
            return;
        }

        var user = await signedInUser.HandleAsync(userId, CancellationToken.None);

        if (user?.Roles.Contains(Role.AdministratorCode, StringComparer.OrdinalIgnoreCase) == true)
        {
            context.Succeed(requirement);
        }
    }
}
