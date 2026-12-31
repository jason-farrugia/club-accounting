using ClubAccounting.Api.Tests.Infrastructure;

namespace ClubAccounting.Api.Tests.Authentication;

public class SigningKeyStartupTests
{
    [Fact]
    public void Development_starts_without_a_signing_key()
    {
        using var factory = new ApiFactory(signingKey: string.Empty);

        using var client = factory.CreateClient();
    }

    [Fact]
    public void Production_without_a_signing_key_fails_naming_the_setting()
    {
        using var factory = new ApiFactory("Production", signingKey: string.Empty);

        var log = StartAndFail(factory);

        Assert.Contains("Jwt:SigningKey is not configured", log);
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public void A_short_signing_key_fails_without_printing_it(string environment)
    {
        const string shortKey = "short-secret-value";
        using var factory = new ApiFactory(environment, signingKey: shortKey);

        var log = StartAndFail(factory);

        Assert.Contains("Jwt:SigningKey is too short", log);
        Assert.DoesNotContain(shortKey, log);
    }

    // The test host may replace the startup exception with an ObjectDisposedException, so read what was logged.
    private static string StartAndFail(ApiFactory factory)
    {
        var exception = Assert.ThrowsAny<Exception>(() => factory.CreateClient());

        return string.Join('\n', factory.Logs.Entries.Select(entry => entry.Message).Append(exception.ToString()));
    }
}
