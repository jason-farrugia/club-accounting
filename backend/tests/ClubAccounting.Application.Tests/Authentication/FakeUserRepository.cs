using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Authentication;

internal sealed class FakeUserRepository : IUserRepository
{
    public User? User { get; set; }

    public Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return Task.FromResult(User?.Username == username ? User : null);
    }

    public Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return Task.FromResult(User?.Id == id ? User : null);
    }

    public Task AddAsync(User user, CancellationToken cancellationToken)
    {
        User = user;

        return Task.CompletedTask;
    }
}
