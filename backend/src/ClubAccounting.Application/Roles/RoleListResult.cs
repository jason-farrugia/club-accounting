using ClubAccounting.Application.Common;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Roles;

/// <summary>Either the asked page or the messages for an invalid request.</summary>
public record RoleListResult(PagedResult<Role>? Page, IReadOnlyDictionary<string, string[]> Errors);
