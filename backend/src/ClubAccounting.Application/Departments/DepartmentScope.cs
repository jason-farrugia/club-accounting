namespace ClubAccounting.Application.Departments;

/// <summary>Which departments a user may access: every one, or only those with the listed ids.</summary>
public record DepartmentScope
{
    private DepartmentScope(bool isAll, IReadOnlyList<long> ids)
    {
        IsAll = isAll;
        Ids = ids;
    }

    public static DepartmentScope All { get; } = new(true, []);

    public static DepartmentScope None { get; } = new(false, []);

    public bool IsAll { get; }

    /// <summary>The accessible departments, when not <see cref="IsAll"/>.</summary>
    public IReadOnlyList<long> Ids { get; }

    public static DepartmentScope Only(IReadOnlyList<long> ids)
    {
        return new DepartmentScope(false, ids);
    }

    public bool Includes(long departmentId)
    {
        return IsAll || Ids.Contains(departmentId);
    }
}
