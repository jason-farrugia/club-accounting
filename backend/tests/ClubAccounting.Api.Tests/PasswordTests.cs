using ClubAccounting.Application.Authentication;
using ClubAccounting.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace ClubAccounting.Api.Tests;

public sealed class PasswordTests
{
    [Fact]
    public void HashesAreSaltedAndOnlyVerifyForTheRealUser()
    {
        using var database = new TestDatabase();
        using var factory = new ApiFactory(database);
        var passwords = factory.Services.GetRequiredService<IPasswordService>();
        var user = new User { Username = "admin", PasswordHash = string.Empty };
        user.PasswordHash = passwords.Hash(user, "pass");
        Assert.NotEqual(user.PasswordHash, passwords.Hash(user, "pass"));
        Assert.True(passwords.Verify(user, "pass"));
        Assert.False(passwords.Verify(null, "pass"));
    }
}
