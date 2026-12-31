using ClubAccounting.Application.Roles;

namespace ClubAccounting.Application.Authentication;

public class GetSignedInUserHandler(IUserRepository users, IRoleRepository roles)
{
    /// <returns>The user with the roles stored now, or <see langword="null"/> when the user does not exist.</returns>
    public async Task<SignedInUser?> HandleAsync(long userId, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(userId, cancellationToken);

        return user is null
            ? null
            : new SignedInUser(user.Id, user.Username, await roles.GetCodesForUserAsync(userId, cancellationToken));
    }
}
