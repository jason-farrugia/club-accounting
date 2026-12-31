using ClubAccounting.Application.Common;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Roles;

public interface IRoleRepository
{
    Task<PagedResult<Role>> ListAsync(ListQuery query, CancellationToken cancellationToken);

    Task<Role?> FindByIdAsync(long id, CancellationToken cancellationToken);

    /// <returns>The roles that exist among the ids.</returns>
    Task<IReadOnlyList<Role>> FindByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken);

    /// <returns>The roles of each user, by code.</returns>
    Task<ILookup<long, Role>> GetForUsersAsync(IReadOnlyCollection<long> userIds, CancellationToken cancellationToken);

    Task<Role?> FindByCodeAsync(string code, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetCodesForUserAsync(long userId, CancellationToken cancellationToken);

    Task<bool> IsAssignedAsync(long roleId, CancellationToken cancellationToken);

    Task<bool> IsAssignedToUserAsync(long userId, long roleId, CancellationToken cancellationToken);

    /// <returns><see cref="RoleSaveOutcome.Saved"/> or <see cref="RoleSaveOutcome.DuplicateCode"/>.</returns>
    Task<RoleSaveOutcome> AddAsync(Role role, CancellationToken cancellationToken);

    /// <summary>Saves the changes made to a role returned by this repository.</summary>
    Task<RoleSaveOutcome> UpdateAsync(Role role, CancellationToken cancellationToken);

    Task<RoleDeleteOutcome> DeleteAsync(long id, CancellationToken cancellationToken);

    Task AssignAsync(UserRole userRole, CancellationToken cancellationToken);
}
