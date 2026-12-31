using ClubAccounting.Application.Common;

namespace ClubAccounting.Application.Users;

/// <summary>Either the asked page or the messages for an invalid request.</summary>
public record UserListResult(PagedResult<UserDetails>? Page, IReadOnlyDictionary<string, string[]> Errors);
