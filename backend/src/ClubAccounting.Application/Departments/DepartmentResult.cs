using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Departments;

/// <summary>The outcome of creating or updating a department.</summary>
public record DepartmentResult(
    DepartmentStatus Status,
    Department? Department = null,
    IReadOnlyDictionary<string, string[]>? Errors = null);
