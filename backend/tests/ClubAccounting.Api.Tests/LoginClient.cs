using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ClubAccounting.Api.Tests;

internal static class LoginClient
{
    public static async Task<JsonElement> LoginAsync(this HttpClient client, string password = "pass")
    {
        using var response = await client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
