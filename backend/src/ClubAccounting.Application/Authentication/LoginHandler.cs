namespace ClubAccounting.Application.Authentication;

public sealed class LoginHandler(IUserLookup users, IPasswordService passwords,
    ITokenIssuer issuer, IRefreshTokenStore store)
{
    public async Task<LoginResult?> HandleAsync(LoginInput input, CancellationToken cancellationToken)
    {
        var user = await users.FindAsync(input.Username, cancellationToken);
        if (!passwords.Verify(user, input.Password) || user is null)
        {
            return null;
        }

        var tokens = issuer.Issue(user);
        await store.StoreAsync(tokens.Storage, cancellationToken);
        return tokens.Result;
    }
}
