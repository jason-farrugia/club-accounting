using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Infrastructure.Persistence.Repositories;

internal sealed class UserLookup(ClubAccountingDbContext db) : IUserLookup
{
    public Task<User?> FindAsync(string username, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Username == username, cancellationToken);
}
