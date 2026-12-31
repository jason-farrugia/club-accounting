using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Authentication;

public class LoginHandler(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IPasswordHasher passwordHasher,
    ITokenIssuer tokenIssuer)
{
    /// <returns>The issued tokens, or <see langword="null"/> when the username or password is wrong or the user is inactive.</returns>
    public async Task<LoginResult?> HandleAsync(string username, string password, CancellationToken cancellationToken)
    {
        var user = await users.FindByUsernameAsync(username, cancellationToken);
        var passwordMatches = passwordHasher.Verify(user?.PasswordHash ?? passwordHasher.DummyHash, password);

        if (user is null || !passwordMatches || !user.IsActive)
        {
            return null;
        }

        var accessToken = tokenIssuer.IssueAccessToken(user);
        var refreshToken = tokenIssuer.IssueRefreshToken();

        await refreshTokens.AddAsync(
            new RefreshToken(user.Id, refreshToken.Hash, refreshToken.ExpiresAt),
            cancellationToken);

        return new LoginResult(accessToken.Value, refreshToken.Value, accessToken.ExpiresInSeconds);
    }
}
