using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ClubAccounting.Api.Tests;

public sealed class StartupTests
{
    [Theory]
    [InlineData("Production", null)]
    [InlineData("Staging", "")]
    [InlineData("Development", "not-base64")]
    public void InvalidKeyPreventsStartup(string environment, string? key)
    {
        using var database = new TestDatabase();
        using var factory = new ApiFactory(database, environment, key);
        Assert.ThrowsAny<Exception>(() => factory.CreateClient());
        Assert.Contains(factory.Logs.Entries, entry => entry.Message.Contains("Jwt:SigningKey"));
        if (!string.IsNullOrEmpty(key))
        {
            Assert.DoesNotContain(factory.Logs.Entries, entry => entry.Message.Contains(key));
        }
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public void RestartsPreserveAdmin(string environment)
    {
        using var database = new TestDatabase();
        var key = environment == "Development" ? null : ApiFactory.NewSecret();
        var password = ApiFactory.NewSecret();
        using (var first = new ApiFactory(database, environment, key, password))
        {
            using var client = first.CreateClient();
        }
        using var before = database.Open();
        var admin = Assert.Single(before.Users);
        Assert.Equal("admin", admin.Username);
        var expected = environment == "Development" ? "pass" : password;
        Assert.NotEqual(expected, admin.PasswordHash);
        Assert.Equal(PasswordVerificationResult.Success,
            new PasswordHasher<Domain.Entities.User>().VerifyHashedPassword(admin, admin.PasswordHash, expected));

        using var second = new ApiFactory(database, environment, key, ApiFactory.NewSecret());
        using var restarted = second.CreateClient();
        using var after = database.Open();
        var original = Assert.Single(after.Users);
        Assert.Equal(admin.Id, original.Id);
        Assert.Equal(admin.PasswordHash, original.PasswordHash);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void MissingPasswordSkipsCreationWithWarning(string? password)
    {
        using var database = new TestDatabase();
        using var factory = new ApiFactory(database, "Staging", ApiFactory.NewSecret(), password);
        using var client = factory.CreateClient();
        using var context = database.Open();
        Assert.Empty(context.Users);
        Assert.Contains(factory.Logs.Entries, entry => entry.Level == LogLevel.Warning &&
            entry.Message.Contains("Admin:Password"));
    }
}
