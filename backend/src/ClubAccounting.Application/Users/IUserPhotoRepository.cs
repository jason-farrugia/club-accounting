using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

public interface IUserPhotoRepository
{
    Task<UserPhoto?> FindAsync(long userId, CancellationToken cancellationToken);

    /// <summary>Saves a new photo, or the changes made to one returned by this repository.</summary>
    Task SaveAsync(UserPhoto photo, CancellationToken cancellationToken);

    /// <summary>Removes the user's photo, if any.</summary>
    Task RemoveAsync(long userId, CancellationToken cancellationToken);
}
