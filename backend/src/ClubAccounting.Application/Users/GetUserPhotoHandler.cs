using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

public class GetUserPhotoHandler(IUserPhotoRepository photos)
{
    public Task<UserPhoto?> HandleAsync(long userId, CancellationToken cancellationToken)
    {
        return photos.FindAsync(userId, cancellationToken);
    }
}
