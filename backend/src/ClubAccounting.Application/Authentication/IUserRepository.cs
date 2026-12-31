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

    /// <summary>Adds the user and gives them the roles, or does neither.</summary>
    Task<UserSaveOutcome> AddAsync(User user, IReadOnlyCollection<long> roleIds, CancellationToken cancellationToken);

    /// <summary>
    /// Saves the changes made to a user returned by this repository and replaces their roles. The user counts as
    /// changed also when only the roles differ.
    /// </summary>
    Task<UserSaveOutcome> UpdateAsync(User user, IReadOnlyCollection<long> roleIds, CancellationToken cancellationToken);

    /// <summary>Saves the changes made to a user returned by this repository, leaving the roles alone.</summary>
    /// <returns>
    /// <see cref="UserSaveOutcome.Saved"/>, or <see cref="UserSaveOutcome.Stale"/> when the user was changed in the
    /// meantime. The user then holds the stored values again.
    /// </returns>
    Task<UserSaveOutcome> UpdateAsync(User user, CancellationToken cancellationToken);
}
