using System.Security.Claims;
using ClubAccounting.Api.Authentication;
using ClubAccounting.Api.Authorization;
using ClubAccounting.Api.Common;
using ClubAccounting.Application.Common;
using ClubAccounting.Application.Departments;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Departments;

/// <summary>
/// Administrators maintain departments; Department Accountants read the ones assigned to them.
/// </summary>
public static class DepartmentEndpoints
{
    private const string Url = "/api/departments";

    public static IEndpointRouteBuilder MapDepartments(this IEndpointRouteBuilder endpoints)
    {
        var departments = endpoints.MapGroup(Url)
            .RequireAuthorization(AuthorizationPolicies.AdministratorOrDepartmentAccountant);

        departments.MapGet(string.Empty, ListAsync);
        departments.MapGet("/{id:long}", GetAsync);
        departments.MapPost(string.Empty, CreateAsync).RequireAuthorization(AuthorizationPolicies.Administrator);
        departments.MapPut("/{id:long}", UpdateAsync).RequireAuthorization(AuthorizationPolicies.Administrator);
        departments.MapDelete("/{id:long}", DeleteAsync).RequireAuthorization(AuthorizationPolicies.Administrator);

        return endpoints;
    }

    private static async Task<Results<Ok<PagedResponse<DepartmentResponse>>, ValidationProblem>> ListAsync(
        string? page,
        string? pageSize,
        string? search,
        string? sort,
        string? direction,
        ClaimsPrincipal principal,
        ListDepartmentsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            principal.GetUserId()!.Value,
            new ListRequest(page, pageSize, search, sort, direction),
            cancellationToken);

        return result.Page is null
            ? TypedResults.ValidationProblem(result.Errors)
            : TypedResults.Ok(new PagedResponse<DepartmentResponse>(
                [.. result.Page.Items.Select(DepartmentResponse.From)],
                result.Page.TotalCount));
    }

    private static async Task<Results<Ok<DepartmentResponse>, NotFound>> GetAsync(
        long id,
        ClaimsPrincipal principal,
        GetDepartmentHandler handler,
        CancellationToken cancellationToken)
    {
        var department = await handler.HandleAsync(principal.GetUserId()!.Value, id, cancellationToken);

        return department is null ? TypedResults.NotFound() : TypedResults.Ok(DepartmentResponse.From(department));
    }

    private static async Task<Results<Created<DepartmentResponse>, ValidationProblem, ProblemHttpResult>> CreateAsync(
        CreateDepartmentRequest request,
        CreateDepartmentHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request.Code, request.Description, cancellationToken);

        return result.Status switch
        {
            DepartmentStatus.Success => TypedResults.Created(
                $"{Url}/{result.Department!.Id}",
                DepartmentResponse.From(result.Department)),
            DepartmentStatus.Invalid => TypedResults.ValidationProblem(result.Errors!),
            _ => DepartmentProblems.Conflict(result.Status),
        };
    }

    private static async Task<Results<Ok<DepartmentResponse>, ValidationProblem, NotFound, ProblemHttpResult>>
        UpdateAsync(
            long id,
            UpdateDepartmentRequest request,
            UpdateDepartmentHandler handler,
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
            DepartmentStatus.Success => TypedResults.Ok(DepartmentResponse.From(result.Department!)),
            DepartmentStatus.Invalid => TypedResults.ValidationProblem(result.Errors!),
            DepartmentStatus.NotFound => TypedResults.NotFound(),
            _ => DepartmentProblems.Conflict(result.Status),
        };
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> DeleteAsync(
        long id,
        DeleteDepartmentHandler handler,
        CancellationToken cancellationToken)
    {
        var status = await handler.HandleAsync(id, cancellationToken);

        return status switch
        {
            DepartmentStatus.Success => TypedResults.NoContent(),
            DepartmentStatus.NotFound => TypedResults.NotFound(),
            _ => DepartmentProblems.Conflict(status),
        };
    }
}
