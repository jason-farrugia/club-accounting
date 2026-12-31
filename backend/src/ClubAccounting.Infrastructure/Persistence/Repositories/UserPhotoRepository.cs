using ClubAccounting.Application.Users;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Infrastructure.Persistence.Repositories;

public class UserPhotoRepository(ClubAccountingDbContext dbContext) : IUserPhotoRepository
{
    public Task<UserPhoto?> FindAsync(long userId, CancellationToken cancellationToken)
    {
        return dbContext.UserPhotos.SingleOrDefaultAsync(photo => photo.UserId == userId, cancellationToken);
    }

    public async Task SaveAsync(UserPhoto photo, CancellationToken cancellationToken)
    {
        if (dbContext.Entry(photo).State == EntityState.Detached)
        {
            dbContext.UserPhotos.Add(photo);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(long userId, CancellationToken cancellationToken)
    {
        // Without loading the image or checking its row version.
        await dbContext.UserPhotos.Where(photo => photo.UserId == userId).ExecuteDeleteAsync(cancellationToken);
    }
}
