using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClubAccounting.Api.Tests;

public sealed class BearerTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ProtectedByDefaultAndIdentifiesCaller(bool temporaryKey)
    {
        using var database = new TestDatabase();
        using var factory = new ApiFactory(database, key: temporaryKey ? null : ApiFactory.NewSecret());
        using var client = factory.CreateClient();
        using var anonymous = await client.GetAsync("/test/caller");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        var login = await client.LoginAsync();
        var token = login.GetProperty("accessToken").GetString()!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var caller = await client.GetFromJsonAsync<JsonElement>("/test/caller");
        using var context = database.Open();
        var user = Assert.Single(context.Users);
        Assert.Equal(user.Username, caller.GetProperty("name").GetString());
        Assert.Equal(user.Id.ToString(CultureInfo.InvariantCulture), caller.GetProperty("id").GetString());

        var signature = token.LastIndexOf('.') + 1;
        var altered = token[..signature] + (token[signature] == 'A' ? 'B' : 'A') + token[(signature + 1)..];
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", altered);
        using var tampered = await client.GetAsync("/test/caller");
        Assert.Equal(HttpStatusCode.Unauthorized, tampered.StatusCode);
    }

    [Fact]
    public async Task RejectsRecentlyExpiredSignedToken()
    {
        using var database = new TestDatabase();
        var key = ApiFactory.NewSecret();
        using var factory = new ApiFactory(database, key: key);
        using var client = factory.CreateClient();
        var expired = DateTime.UtcNow.AddSeconds(-1);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "ClubAccounting.Api",
            Audience = "ClubAccounting.Client",
            Claims = new Dictionary<string, object> { ["sub"] = "1", ["name"] = "admin" },
            IssuedAt = expired.AddMinutes(-15),
            NotBefore = expired.AddMinutes(-15),
            Expires = expired,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(key)),
                SecurityAlgorithms.HmacSha256)
        });
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("/test/caller");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
