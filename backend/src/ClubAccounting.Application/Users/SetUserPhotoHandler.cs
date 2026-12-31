using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

public class SetUserPhotoHandler(IUserRepository users, IUserPhotoRepository photos)
{
    public const string Field = "photo";
    public const string Message = "Choose a JPEG or PNG image of at most 2 MB.";

    /// <returns>
    /// <see cref="UserStatus.Success"/>, <see cref="UserStatus.NotFound"/> or <see cref="UserStatus.Invalid"/>
    /// with <see cref="Message"/>.
    /// </returns>
    public async Task<UserStatus> HandleAsync(long userId, byte[] content, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync(userId, cancellationToken) is null)
        {
            return UserStatus.NotFound;
        }

        if (!UserPhoto.Accepts(content))
        {
            return UserStatus.Invalid;
        }

        var photo = await photos.FindAsync(userId, cancellationToken);

        if (photo is null)
        {
            photo = new UserPhoto(userId, content);
        }
        else
        {
            photo.SetContent(content);
        }

        await photos.SaveAsync(photo, cancellationToken);

        return UserStatus.Success;
    }
}
