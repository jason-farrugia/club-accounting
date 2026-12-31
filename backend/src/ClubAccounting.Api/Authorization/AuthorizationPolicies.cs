namespace ClubAccounting.Api.Authorization;

public static class AuthorizationPolicies
{
    /// <summary>A signed-in user who holds the ADMIN role now.</summary>
    public const string Administrator = "Administrator";

    /// <summary>The user named by the route, or a user who holds the ADMIN role now.</summary>
    public const string AdministratorOrSelf = "AdministratorOrSelf";
}
