using System.Security.Claims;
using ClubAccounting.Api.Authentication;
using ClubAccounting.Api.Authorization;
using ClubAccounting.Api.Common;
using ClubAccounting.Application.Common;
using ClubAccounting.Application.Users;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Users;

public static class UserEndpoints
{
    private const string Url = "/api/users";

    public static IEndpointRouteBuilder MapUsers(this IEndpointRouteBuilder endpoints)
    {
        var users = endpoints.MapGroup(Url).RequireAuthorization(AuthorizationPolicies.Administrator);

        users.MapGet(string.Empty, ListAsync);
        users.MapGet("/{id:long}", GetAsync);
        users.MapPost(string.Empty, CreateAsync);
        users.MapPut("/{id:long}", UpdateAsync);
        users.MapPost("/{id:long}/deactivate", DeactivateAsync);
        users.MapPost("/{id:long}/reactivate", ReactivateAsync);

        return endpoints;
    }

    private static async Task<Results<Ok<PagedResponse<UserResponse>>, ValidationProblem>> ListAsync(
        string? page,
        string? pageSize,
        string? search,
        string? sort,
        string? direction,
        ListUsersHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new ListRequest(page, pageSize, search, sort, direction),
            cancellationToken);

        return result.Page is null
            ? TypedResults.ValidationProblem(result.Errors)
            : TypedResults.Ok(new PagedResponse<UserResponse>(
                [.. result.Page.Items.Select(UserResponse.From)],
                result.Page.TotalCount));
    }

    private static async Task<Results<Ok<UserResponse>, NotFound>> GetAsync(
        long id,
        GetUserHandler handler,
        CancellationToken cancellationToken)
    {
        var user = await handler.HandleAsync(id, cancellationToken);

        return user is null ? TypedResults.NotFound() : TypedResults.Ok(UserResponse.From(user));
    }

    private static async Task<Results<Created<UserResponse>, ValidationProblem, ProblemHttpResult>> CreateAsync(
        CreateUserRequest request,
        CreateUserHandler handler,
        CancellationToken cancellationToken)
    {
        var data = new UserData(
            request.Username,
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.RoleIds,
            request.DepartmentIds);
        var result = await handler.HandleAsync(data, cancellationToken);

        return result.Status switch
        {
            UserStatus.Success => TypedResults.Created(
                $"{Url}/{result.User!.User.Id}",
                UserResponse.From(result.User)),
            UserStatus.Invalid => TypedResults.ValidationProblem(result.Errors!),
            _ => UserProblems.Conflict(result.Status),
        };
    }

    private static async Task<Results<Ok<UserResponse>, ValidationProblem, NotFound, ProblemHttpResult>> UpdateAsync(
        long id,
        UpdateUserRequest request,
        ClaimsPrincipal principal,
        UpdateUserHandler handler,
        CancellationToken cancellationToken)
    {
        var data = new UserData(
            request.Username,
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.RoleIds,
            request.DepartmentIds);
        var result = await handler.HandleAsync(
            principal.GetUserId()!.Value,
            id,
            data,
            request.Version,
            cancellationToken);

        return result.Status switch
        {
            UserStatus.Success => TypedResults.Ok(UserResponse.From(result.User!)),
            UserStatus.Invalid => TypedResults.ValidationProblem(result.Errors!),
            UserStatus.NotFound => TypedResults.NotFound(),
            _ => UserProblems.Conflict(result.Status),
        };
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> DeactivateAsync(
        long id,
        ClaimsPrincipal principal,
        DeactivateUserHandler handler,
        CancellationToken cancellationToken)
    {
        return ToResult(await handler.HandleAsync(principal.GetUserId()!.Value, id, cancellationToken));
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> ReactivateAsync(
        long id,
        ReactivateUserHandler handler,
        CancellationToken cancellationToken)
    {
        return ToResult(await handler.HandleAsync(id, cancellationToken));
    }

    private static Results<NoContent, NotFound, ProblemHttpResult> ToResult(UserStatus status)
    {
        return status switch
        {
            UserStatus.Success => TypedResults.NoContent(),
            UserStatus.NotFound => TypedResults.NotFound(),
            _ => UserProblems.Conflict(status),
        };
    }
}
