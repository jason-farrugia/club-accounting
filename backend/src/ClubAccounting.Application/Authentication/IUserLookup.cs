using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public interface IUserLookup
{
    Task<User?> FindAsync(string username, CancellationToken cancellationToken);
}
