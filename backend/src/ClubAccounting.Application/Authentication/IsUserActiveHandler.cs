namespace ClubAccounting.Application.Authentication;

public class IsUserActiveHandler(IUserRepository users)
{
    /// <returns><see langword="false"/> also when the user does not exist.</returns>
    public async Task<bool> HandleAsync(long userId, CancellationToken cancellationToken)
    {
        return (await users.FindByIdAsync(userId, cancellationToken))?.IsActive == true;
    }
}
