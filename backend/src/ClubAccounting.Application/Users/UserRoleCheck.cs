namespace ClubAccounting.Application.Users;

/// <summary>The message for a chosen role that does not exist.</summary>
public static class UserRoleCheck
{
    public const string Field = "roleIds";
    public const string Message = "A chosen role does not exist.";

    public static UserResult Unknown()
    {
        return new UserResult(
            UserStatus.Invalid,
            Errors: new Dictionary<string, string[]> { [Field] = [Message] });
    }
}
