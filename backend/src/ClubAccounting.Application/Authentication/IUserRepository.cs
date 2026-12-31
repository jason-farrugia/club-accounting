using ClubAccounting.Application.Common;
using ClubAccounting.Application.Users;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public interface IUserRepository
{
    Task<PagedResult<User>> ListAsync(ListQuery query, CancellationToken cancellationToken);

    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken);

    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken);

    Task AddAsync(User user, CancellationToken cancellationToken);

    /// <summary>Adds the user with the roles and departments, or does nothing.</summary>
    Task<UserSaveOutcome> AddAsync(
        User user,
        IReadOnlyCollection<long> roleIds,
        IReadOnlyCollection<long> departmentIds,
        CancellationToken cancellationToken);

    /// <summary>
    /// Saves the changes made to a user returned by this repository and replaces their roles and departments. The
    /// user counts as changed also when only those differ.
    /// </summary>
    Task<UserSaveOutcome> UpdateAsync(
        User user,
        IReadOnlyCollection<long> roleIds,
        IReadOnlyCollection<long> departmentIds,
        CancellationToken cancellationToken);

    /// <summary>Saves the changes made to a user returned by this repository, leaving the roles and departments alone.</summary>
    /// <returns>
    /// <see cref="UserSaveOutcome.Saved"/>, or <see cref="UserSaveOutcome.Stale"/> when the user was changed in the
    /// meantime. The user then holds the stored values again.
    /// </returns>
    Task<UserSaveOutcome> UpdateAsync(User user, CancellationToken cancellationToken);
}
