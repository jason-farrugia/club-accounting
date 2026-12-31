using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Infrastructure.Persistence.Repositories;

public class UserRepository(ClubAccountingDbContext dbContext) : IUserRepository
{
    public Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        var normalizedUsername = User.Normalize(username);

        return dbContext.Users.SingleOrDefaultAsync(
            user => user.NormalizedUsername == normalizedUsername,
            cancellationToken);
    }

    public Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return dbContext.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
