namespace ClubAccounting.Application.Common;

/// <summary>The code and description of a record, trimmed and checked.</summary>
public record CodeDescriptionInput(string Code, string Description)
{
    public static CodeDescriptionInput Trimmed(string? code, string? description)
    {
        return new CodeDescriptionInput(code?.Trim() ?? string.Empty, description?.Trim() ?? string.Empty);
    }

    /// <returns>The messages by field; empty when the input is valid.</returns>
    public Dictionary<string, string[]> Validate(int codeMaxLength, int descriptionMaxLength)
    {
        var errors = new Dictionary<string, string[]>();

        Check(errors, "code", "Code", Code, codeMaxLength);
        Check(errors, "description", "Description", Description, descriptionMaxLength);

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
