using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Roles;

/// <summary>The outcome of creating, updating or deleting a role.</summary>
public record RoleResult(
    RoleStatus Status,
    Role? Role = null,
    IReadOnlyDictionary<string, string[]>? Errors = null);
