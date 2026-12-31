using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

/// <summary>A user with the roles they hold and the departments assigned to them.</summary>
public record UserDetails(User User, IReadOnlyList<Role> Roles, IReadOnlyList<long> DepartmentIds);
