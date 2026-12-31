namespace ClubAccounting.Application.Users;

/// <summary>The data of a user to save, as received. <see cref="UserInput"/> checks it.</summary>
public record UserData(
    string? Username,
    string? FirstName,
    string? LastName,
    string? Email,
    string? Password,
    IReadOnlyList<long>? RoleIds,
    IReadOnlyList<long>? DepartmentIds = null);
