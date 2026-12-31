using ClubAccounting.Application.Departments;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Departments;

/// <summary>The 409 answers of the department endpoints. The screen shows their titles.</summary>
public static class DepartmentProblems
{
    public const string DuplicateCode = "A department with this code already exists.";
    public const string InUse = "The department cannot be deleted because users are assigned to it.";
    public const string Stale = "This department was changed by someone else. Reload it and try again.";

    public static ProblemHttpResult Conflict(DepartmentStatus status)
    {
        return status switch
        {
            // "field" lets the form place the message without reading the title.
            DepartmentStatus.DuplicateCode => Problem(DuplicateCode, "code"),
            DepartmentStatus.InUse => Problem(InUse),
            DepartmentStatus.Stale => Problem(Stale),
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
        };
    }

    private static ProblemHttpResult Problem(string title, string? field = null)
    {
        return TypedResults.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: title,
            extensions: field is null ? null : new Dictionary<string, object?> { ["field"] = field });
    }
}
