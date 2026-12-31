using System.Security.Claims;
using ClubAccounting.Application.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Authentication;

public static class CurrentUserEndpoint
{
    public static IEndpointRouteBuilder MapCurrentUser(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/auth/me", HandleAsync);

        return endpoints;
    }

    private static async Task<Results<Ok<CurrentUserResponse>, UnauthorizedHttpResult>> HandleAsync(
        ClaimsPrincipal principal,
        GetSignedInUserHandler handler,
        CancellationToken cancellationToken)
    {
        var user = principal.GetUserId() is { } userId
            ? await handler.HandleAsync(userId, cancellationToken)
            : null;

        return user is null
            ? TypedResults.Unauthorized()
            : TypedResults.Ok(new CurrentUserResponse(user.Id, user.Username, user.Roles));
    }
}
