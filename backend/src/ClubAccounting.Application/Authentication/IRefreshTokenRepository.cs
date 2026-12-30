using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
}
