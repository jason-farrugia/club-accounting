using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Roles;

/// <summary>The code and description of a role, trimmed and checked.</summary>
public record RoleInput(string Code, string Description)
{
    public static RoleInput Trimmed(string? code, string? description)
    {
        return new RoleInput(code?.Trim() ?? string.Empty, description?.Trim() ?? string.Empty);
    }

    /// <returns>The messages by field; empty when the input is valid.</returns>
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        Check(errors, "code", "Code", Code, Role.CodeMaxLength);
        Check(errors, "description", "Description", Description, Role.DescriptionMaxLength);

        return errors;
    }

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
