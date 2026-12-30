using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Infrastructure.Persistence.Repositories;

internal sealed class RefreshTokenStore(ClubAccountingDbContext db) : IRefreshTokenStore
{
    public async Task StoreAsync(RefreshToken token, CancellationToken cancellationToken)
    {
        db.RefreshTokens.Add(token);
        await db.SaveChangesAsync(cancellationToken);
    }
}
