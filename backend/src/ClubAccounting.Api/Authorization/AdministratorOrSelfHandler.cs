using System.Globalization;
using ClubAccounting.Api.Authentication;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace ClubAccounting.Api.Authorization;

/// <summary>Allows the user named by the route's <c>id</c>, and administrators.</summary>
public class AdministratorOrSelfHandler(GetSignedInUserHandler signedInUser)
    : AuthorizationHandler<AdministratorOrSelfRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AdministratorOrSelfRequirement requirement)
    {
        if (context.User.GetUserId() is not { } userId || context.Resource is not HttpContext httpContext)
        {
            return;
        }

        var routeId = Convert.ToString(httpContext.Request.RouteValues["id"], CultureInfo.InvariantCulture);

        if (routeId == userId.ToString(CultureInfo.InvariantCulture))
        {
            context.Succeed(requirement);
            return;
        }

        var user = await signedInUser.HandleAsync(userId, CancellationToken.None);

        if (user?.Roles.Contains(Role.AdministratorCode, StringComparer.OrdinalIgnoreCase) == true)
        {
            context.Succeed(requirement);
        }
    }
}
