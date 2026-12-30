using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Authentication;

public class LoginHandlerTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeRefreshTokenRepository _refreshTokens = new();
    private readonly FakePasswordHasher _passwordHasher = new();
    private readonly FakeTokenIssuer _tokenIssuer = new();

    [Fact]
    public async Task Success_returns_tokens_and_stores_only_the_refresh_token_hash()
    {
        _users.User = new User("admin", "hash:secret") { Id = 7 };

        var result = await LoginAsync("admin", "secret");

        Assert.Equal(new LoginResult("access", "refresh", 900), result);
        var stored = Assert.Single(_refreshTokens.Added);
        Assert.Equal(7, stored.UserId);
        Assert.Equal("refresh-hash", stored.TokenHash);
        Assert.Equal(FakeTokenIssuer.ExpiresAt, stored.ExpiresAt);
    }

    [Fact]
    public async Task Wrong_password_gives_no_result_and_stores_nothing()
    {
        _users.User = new User("admin", "hash:secret") { Id = 7 };

        var result = await LoginAsync("admin", "wrong");

        Assert.Null(result);
        Assert.Empty(_refreshTokens.Added);
    }

    [Fact]
    public async Task Unknown_user_still_verifies_a_password_and_stores_nothing()
    {
        var result = await LoginAsync("nobody", "secret");

        Assert.Null(result);
        Assert.Empty(_refreshTokens.Added);
        Assert.Equal([_passwordHasher.DummyHash], _passwordHasher.VerifiedHashes);
    }

    private Task<LoginResult?> LoginAsync(string username, string password)
    {
        var handler = new LoginHandler(_users, _refreshTokens, _passwordHasher, _tokenIssuer);

        return handler.HandleAsync(username, password, CancellationToken.None);
    }
}
