namespace ClubAccounting.Application.Users;

/// <summary>What a new or changed password must hold.</summary>
public static class PasswordRule
{
    public const int MinLength = 8;
    public const string Message = "At least 8 characters with upper case, lower case, a digit and a symbol.";

    public static bool IsSatisfiedBy(string password)
    {
        return password.Length >= MinLength
            && password.Any(char.IsUpper)
            && password.Any(char.IsLower)
            && password.Any(char.IsDigit)
            && password.Any(character => !char.IsLetterOrDigit(character));
    }
}
