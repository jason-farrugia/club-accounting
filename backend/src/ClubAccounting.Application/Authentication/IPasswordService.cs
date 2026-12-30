using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User? user, string password);
}
