using ClubAccounting.Application.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Authentication;

public static class LoginEndpoint
{
    public static IEndpointRouteBuilder MapLogin(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/auth/login", HandleAsync).AllowAnonymous();

        return endpoints;
    }

    private static async Task<Results<Ok<LoginResponse>, ValidationProblem, ProblemHttpResult>> HandleAsync(
        LoginRequest request,
        LoginHandler handler,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(request.Username))
            {
                errors["username"] = ["The username is required."];
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                errors["password"] = ["The password is required."];
            }

            return TypedResults.ValidationProblem(errors);
        }

        var result = await handler.HandleAsync(request.Username, request.Password, cancellationToken);

        // Not Forbid(): that goes through the bearer handler and writes no body.
        return result is null
            ? TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden, title: "Invalid username or password.")
            : TypedResults.Ok(new LoginResponse(result.AccessToken, result.RefreshToken, result.ExpiresInSeconds));
    }
}
