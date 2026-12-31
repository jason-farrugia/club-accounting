using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public interface IUserRepository
{
    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken);

    Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken);

    Task AddAsync(User user, CancellationToken cancellationToken);
}
