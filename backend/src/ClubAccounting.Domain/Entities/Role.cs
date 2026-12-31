using Ardalis.GuardClauses;
using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

public class Role : AuditableEntity
{
    public const int CodeMaxLength = 10;
    public const int DescriptionMaxLength = 100;
    public const string AdministratorCode = "ADMIN";
    public const string DepartmentAccountantCode = "DEPTACC";

    public Role(string code, string description)
    {
        SetCode(code);
        SetDescription(description);
    }

    private Role()
    {
    }

    public string Code { get; private set; } = null!;

    public string NormalizedCode { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public string NormalizedDescription { get; private set; } = null!;

    public bool IsAdministrator => NormalizedCode == AdministratorCode;

    public bool IsDepartmentAccountant => NormalizedCode == DepartmentAccountantCode;

    /// <summary>A role the application relies on: it cannot be deleted or renamed.</summary>
    public bool IsSystem => IsAdministrator || IsDepartmentAccountant;

    /// <summary>The form used for uniqueness, search and sorting, so letter case is ignored.</summary>
    public static string Normalize(string value)
    {
        Guard.Against.Null(value);

        return value.ToUpperInvariant();
    }

    public void SetCode(string code)
    {
        Code = Guard.Against.NullOrWhiteSpace(code).Trim();
        NormalizedCode = Normalize(Code);
    }

    public void SetDescription(string description)
    {
        Description = Guard.Against.NullOrWhiteSpace(description).Trim();
        NormalizedDescription = Normalize(Description);
    }
}
