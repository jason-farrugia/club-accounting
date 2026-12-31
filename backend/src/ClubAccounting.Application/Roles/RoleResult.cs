using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Roles;

/// <summary>The outcome of creating or updating a role.</summary>
public record RoleResult(
    RoleStatus Status,
    Role? Role = null,
    IReadOnlyDictionary<string, string[]>? Errors = null);
