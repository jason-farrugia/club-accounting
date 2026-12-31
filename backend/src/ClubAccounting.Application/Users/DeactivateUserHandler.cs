using ClubAccounting.Application.Authentication;

namespace ClubAccounting.Application.Users;

public class DeactivateUserHandler(IUserRepository users)
{
    /// <param name="callerId">The signed-in user, who cannot deactivate themselves.</param>
    public async Task<UserStatus> HandleAsync(long callerId, long id, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(id, cancellationToken);

        if (user is null)
        {
            return UserStatus.NotFound;
        }

        if (user.IsAdministratorAccount)
        {
            return UserStatus.AdministratorDeactivation;
        }

        if (user.Id == callerId)
        {
            return UserStatus.OwnDeactivation;
        }

        user.Deactivate();

        // An edit made in the meantime must not fail the change, so it is applied once more to the stored user.
        if (await users.UpdateAsync(user, cancellationToken) == UserSaveOutcome.Stale)
        {
            user.Deactivate();

            if (await users.UpdateAsync(user, cancellationToken) == UserSaveOutcome.Stale)
            {
                return UserStatus.Stale;
            }
        }

        return UserStatus.Success;
    }
}
