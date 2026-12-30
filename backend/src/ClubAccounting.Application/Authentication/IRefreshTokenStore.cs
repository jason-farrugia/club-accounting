using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public interface IRefreshTokenStore
{
    Task StoreAsync(RefreshToken token, CancellationToken cancellationToken);
}
