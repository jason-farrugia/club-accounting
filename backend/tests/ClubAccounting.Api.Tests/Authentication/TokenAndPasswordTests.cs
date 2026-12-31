using ClubAccounting.Application.Authentication;
using ClubAccounting.Infrastructure.Authentication;
using Microsoft.Extensions.Options;

namespace ClubAccounting.Api.Tests.Authentication;

public class TokenAndPasswordTests
{
    [Fact]
    public void Password_hashes_are_salted_and_verifiable()
    {
        var hasher = new PasswordHasherAdapter();

        var first = hasher.Hash("pass");
        var second = hasher.Hash("pass");

        Assert.NotEqual(first, second);
        Assert.True(hasher.Verify(first, "pass"));
        Assert.False(hasher.Verify(first, "Pass"));
        Assert.False(hasher.Verify(hasher.DummyHash, "pass"));
    }

    [Fact]
    public void Refresh_tokens_are_random_and_differ_from_their_hash()
    {
        var issuer = new JwtTokenIssuer(Options.Create(new JwtSettings()), TimeProvider.System);

        var first = issuer.IssueRefreshToken();
        var second = issuer.IssueRefreshToken();

        Assert.NotEqual(first.Value, second.Value);
        Assert.NotEqual(first.Value, first.Hash);
        Assert.Equal(43, first.Value.Length);
    }
}
