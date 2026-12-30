using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Authentication;

internal sealed class FakeRefreshTokenRepository : IRefreshTokenRepository
{
    public List<RefreshToken> Added { get; } = [];

    public Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
    {
        Added.Add(refreshToken);

        return Task.CompletedTask;
    }
}
