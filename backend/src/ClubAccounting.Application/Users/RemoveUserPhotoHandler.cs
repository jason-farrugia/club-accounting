using ClubAccounting.Application.Authentication;

namespace ClubAccounting.Application.Users;

public class RemoveUserPhotoHandler(IUserRepository users, IUserPhotoRepository photos)
{
    /// <returns><see cref="UserStatus.Success"/> or <see cref="UserStatus.NotFound"/>.</returns>
    public async Task<UserStatus> HandleAsync(long userId, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync(userId, cancellationToken) is null)
        {
            return UserStatus.NotFound;
        }

        await photos.RemoveAsync(userId, cancellationToken);

        return UserStatus.Success;
    }
}
