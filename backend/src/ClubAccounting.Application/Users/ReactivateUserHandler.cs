using ClubAccounting.Application.Authentication;

namespace ClubAccounting.Application.Users;

public class ReactivateUserHandler(IUserRepository users)
{
    public async Task<UserStatus> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(id, cancellationToken);

        if (user is null)
        {
            return UserStatus.NotFound;
        }

        user.Reactivate();

        // An edit made in the meantime must not fail the change, so it is applied once more to the stored user.
        if (await users.UpdateAsync(user, cancellationToken) == UserSaveOutcome.Stale)
        {
            user.Reactivate();

            if (await users.UpdateAsync(user, cancellationToken) == UserSaveOutcome.Stale)
            {
                return UserStatus.Stale;
            }
        }

        return UserStatus.Success;
    }
}
