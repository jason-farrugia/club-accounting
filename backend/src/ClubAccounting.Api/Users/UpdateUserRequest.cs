namespace ClubAccounting.Api.Users;

public record UpdateUserRequest(
    string? Username,
    string? FirstName,
    string? LastName,
    string? Email,
    string? Password,
    IReadOnlyList<long>? RoleIds,
    IReadOnlyList<long>? DepartmentIds,
    string? Version);
