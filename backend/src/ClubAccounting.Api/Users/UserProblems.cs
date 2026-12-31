using ClubAccounting.Application.Users;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Users;

/// <summary>The 409 answers of the user endpoints. The screen shows their titles.</summary>
public static class UserProblems
{
    public const string DuplicateUsername = "A user with this username already exists.";
    public const string DuplicateEmail = "A user with this email address already exists.";
    public const string Stale = "This user was changed by someone else. Reload it and try again.";
    public const string AdministratorDeactivation = "The admin account cannot be deactivated.";
    public const string AdministratorRename = "The username of the admin account cannot be changed.";
    public const string AdministratorRoleRemoval = "The admin account always has the ADMIN role.";
    public const string OwnDeactivation = "You cannot deactivate your own account.";
    public const string OwnAdministratorRoleRemoval = "You cannot remove your own ADMIN role.";

    public static ProblemHttpResult Conflict(UserStatus status)
    {
        return status switch
        {
            // "field" lets the form place the message without reading the title.
            UserStatus.DuplicateUsername => Problem(DuplicateUsername, "username"),
            UserStatus.DuplicateEmail => Problem(DuplicateEmail, "email"),
            UserStatus.Stale => Problem(Stale),
            UserStatus.AdministratorDeactivation => Problem(AdministratorDeactivation),
            UserStatus.AdministratorRename => Problem(AdministratorRename),
            UserStatus.AdministratorRoleRemoval => Problem(AdministratorRoleRemoval),
            UserStatus.OwnDeactivation => Problem(OwnDeactivation),
            UserStatus.OwnAdministratorRoleRemoval => Problem(OwnAdministratorRoleRemoval),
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
