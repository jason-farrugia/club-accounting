namespace ClubAccounting.Api.Users;

public record CreateUserRequest(
    string? Username,
    string? FirstName,
    string? LastName,
    string? Email,
    string? Password,
    IReadOnlyList<long>? RoleIds,
    IReadOnlyList<long>? DepartmentIds);
