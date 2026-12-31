using System.Text.RegularExpressions;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

/// <summary>The data of a user, trimmed and checked. A <see langword="null"/> password means none was given.</summary>
public partial record UserInput(
    string Username,
    string FirstName,
    string LastName,
    string Email,
    string? Password,
    IReadOnlyList<long> RoleIds,
    IReadOnlyList<long> DepartmentIds)
{
    public static UserInput From(UserData data)
    {
        return new UserInput(
            data.Username?.Trim() ?? string.Empty,
            data.FirstName?.Trim() ?? string.Empty,
            data.LastName?.Trim() ?? string.Empty,
            data.Email?.Trim() ?? string.Empty,
            // Not trimmed: spaces are part of a password.
            string.IsNullOrWhiteSpace(data.Password) ? null : data.Password,
            [.. (data.RoleIds ?? []).Distinct()],
            [.. (data.DepartmentIds ?? []).Distinct()]);
    }

    /// <returns>The messages by field; empty when the input is valid.</returns>
    public Dictionary<string, string[]> Validate(bool passwordRequired)
    {
        var errors = new Dictionary<string, string[]>();

        Check(errors, "username", "Username", Username, User.UsernameMaxLength);
        Check(errors, "firstName", "First name", FirstName, User.NameMaxLength);
        Check(errors, "lastName", "Last name", LastName, User.NameMaxLength);
        Check(errors, "email", "Email address", Email, User.EmailMaxLength);

        if (!errors.ContainsKey("email") && !EmailPattern().IsMatch(Email))
        {
            errors["email"] = ["Enter a valid email address."];
        }

        if (Password is null)
        {
            if (passwordRequired)
            {
                errors["password"] = ["Password is required."];
            }
        }
        else if (!PasswordRule.IsSatisfiedBy(Password))
        {
            errors["password"] = [PasswordRule.Message];
        }

        return errors;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();

    private static void Check(
        Dictionary<string, string[]> errors,
        string field,
        string label,
        string value,
        int maxLength)
    {
        if (value.Length == 0)
        {
            errors[field] = [$"{label} is required."];
        }
        else if (value.Length > maxLength)
        {
            errors[field] = [$"{label} must be at most {maxLength} characters."];
        }
    }
}
