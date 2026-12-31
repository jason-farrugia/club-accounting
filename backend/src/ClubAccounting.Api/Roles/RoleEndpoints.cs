using ClubAccounting.Api.Authorization;
using ClubAccounting.Api.Common;
using ClubAccounting.Application.Common;
using ClubAccounting.Application.Roles;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Roles;

public static class RoleEndpoints
{
    private const string Url = "/api/roles";

    public static IEndpointRouteBuilder MapRoles(this IEndpointRouteBuilder endpoints)
    {
        var roles = endpoints.MapGroup(Url).RequireAuthorization(AuthorizationPolicies.Administrator);

        roles.MapGet(string.Empty, ListAsync);
        roles.MapGet("/{id:long}", GetAsync);
        roles.MapPost(string.Empty, CreateAsync);
        roles.MapPut("/{id:long}", UpdateAsync);
        roles.MapDelete("/{id:long}", DeleteAsync);

        return endpoints;
    }

    private static async Task<Results<Ok<PagedResponse<RoleResponse>>, ValidationProblem>> ListAsync(
        string? page,
        string? pageSize,
        string? search,
        string? sort,
        string? direction,
        ListRolesHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new ListRequest(page, pageSize, search, sort, direction),
            cancellationToken);

        return result.Page is null
            ? TypedResults.ValidationProblem(result.Errors)
            : TypedResults.Ok(new PagedResponse<RoleResponse>(
                [.. result.Page.Items.Select(RoleResponse.From)],
                result.Page.TotalCount));
    }

    private static async Task<Results<Ok<RoleResponse>, NotFound>> GetAsync(
        long id,
        GetRoleHandler handler,
        CancellationToken cancellationToken)
    {
        var role = await handler.HandleAsync(id, cancellationToken);

        return role is null ? TypedResults.NotFound() : TypedResults.Ok(RoleResponse.From(role));
    }

    private static async Task<Results<Created<RoleResponse>, ValidationProblem, ProblemHttpResult>> CreateAsync(
        CreateRoleRequest request,
        CreateRoleHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request.Code, request.Description, cancellationToken);

        return result.Status switch
        {
            RoleStatus.Success => TypedResults.Created($"{Url}/{result.Role!.Id}", RoleResponse.From(result.Role)),
            RoleStatus.Invalid => TypedResults.ValidationProblem(result.Errors!),
            _ => RoleProblems.ForSave(result.Status),
        };
    }

    private static async Task<Results<Ok<RoleResponse>, ValidationProblem, NotFound, ProblemHttpResult>> UpdateAsync(
        long id,
        UpdateRoleRequest request,
        UpdateRoleHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            id,
            request.Code,
            request.Description,
            request.Version,
            cancellationToken);

        return result.Status switch
        {
            RoleStatus.Success => TypedResults.Ok(RoleResponse.From(result.Role!)),
            RoleStatus.Invalid => TypedResults.ValidationProblem(result.Errors!),
            RoleStatus.NotFound => TypedResults.NotFound(),
            _ => RoleProblems.ForSave(result.Status),
        };
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> DeleteAsync(
        long id,
        DeleteRoleHandler handler,
        CancellationToken cancellationToken)
    {
        var status = await handler.HandleAsync(id, cancellationToken);

        return status switch
        {
            RoleStatus.Success => TypedResults.NoContent(),
            RoleStatus.NotFound => TypedResults.NotFound(),
            _ => RoleProblems.ForDelete(status),
        };
    }
}
