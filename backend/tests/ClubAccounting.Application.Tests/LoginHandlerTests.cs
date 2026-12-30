using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests;

public sealed class LoginHandlerTests : IUserLookup, IPasswordService, ITokenIssuer, IRefreshTokenStore
{
    private readonly User user = new() { Username = "admin", PasswordHash = string.Empty, Id = 7 };
    private readonly TaskCompletionSource saved = new();
    private bool verified;
    private IssuedTokens? issued;
    private RefreshToken? stored;

    private Task<LoginResult?> Login(string username, string password) =>
        new LoginHandler(this, this, this, this).HandleAsync(new(username, password), default);

    [Theory]
    [InlineData("unknown", "pass")]
    [InlineData("admin", "incorrect")]
    public async Task RejectsWithoutIssuingOrStoring(string username, string password)
    {
        Assert.Null(await Login(username, password));
        Assert.True(verified);
        Assert.Null(issued);
        Assert.Null(stored);
    }

    [Fact]
    public async Task ReturnsIssuedResultOnlyAfterSaving()
    {
        var login = Login("admin", "pass");
        Assert.False(login.IsCompleted);
        Assert.NotNull(issued);
        Assert.Same(issued.Storage, stored);
        saved.SetResult();
        Assert.Same(issued.Result, await login);
    }

    [Fact]
    public async Task PropagatesWriteFailure()
    {
        saved.SetException(new IOException());
        await Assert.ThrowsAsync<IOException>(() => Login("admin", "pass"));
    }

    Task<User?> IUserLookup.FindAsync(string username, CancellationToken cancellationToken) =>
        Task.FromResult(username == user.Username ? user : null);

    string IPasswordService.Hash(User account, string password) => throw new NotSupportedException();

    bool IPasswordService.Verify(User? account, string password)
    {
        verified = true;
        return password == "pass";
    }

    IssuedTokens ITokenIssuer.Issue(User account) => issued = new(new("access", "refresh", 900),
        new() { UserId = account.Id, TokenHash = new byte[32], ExpiresAt = DateTime.UtcNow.AddDays(1) });

    Task IRefreshTokenStore.StoreAsync(RefreshToken token, CancellationToken cancellationToken)
    {
        stored = token;
        return saved.Task;
    }
}
