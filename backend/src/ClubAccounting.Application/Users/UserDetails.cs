using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

/// <summary>A user with the roles they hold.</summary>
public record UserDetails(User User, IReadOnlyList<Role> Roles);
