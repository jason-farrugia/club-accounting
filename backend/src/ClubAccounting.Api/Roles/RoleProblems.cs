using ClubAccounting.Application.Roles;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Roles;

/// <summary>The 409 answers of the role endpoints. The screen shows their titles.</summary>
public static class RoleProblems
{
    public const string DuplicateCode = "A role with this code already exists.";
    public const string AdministratorDelete = "The ADMIN role cannot be deleted.";
    public const string AdministratorCodeChange = "The code of the ADMIN role cannot be changed.";
    public const string InUse = "The role cannot be deleted because users have it.";
    public const string Stale = "This role was changed by someone else. Reload it and try again.";

    public static ProblemHttpResult ForSave(RoleStatus status)
    {
        return status switch
        {
            // "field" lets the form place the message without reading the title.
            RoleStatus.DuplicateCode => Conflict(
                DuplicateCode,
                new Dictionary<string, object?> { ["field"] = "code" }),
            RoleStatus.ProtectedRole => Conflict(AdministratorCodeChange),
            RoleStatus.Stale => Conflict(Stale),
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
        };
    }

    public static ProblemHttpResult ForDelete(RoleStatus status)
    {
        return status switch
        {
            RoleStatus.ProtectedRole => Conflict(AdministratorDelete),
            RoleStatus.InUse => Conflict(InUse),
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
        };
    }

    private static ProblemHttpResult Conflict(string title, Dictionary<string, object?>? extensions = null)
    {
        return TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: title, extensions: extensions);
    }
}
