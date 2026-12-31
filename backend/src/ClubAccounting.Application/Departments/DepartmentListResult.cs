using ClubAccounting.Application.Common;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Departments;

/// <summary>Either the asked page or the messages for an invalid request.</summary>
public record DepartmentListResult(PagedResult<Department>? Page, IReadOnlyDictionary<string, string[]> Errors);
