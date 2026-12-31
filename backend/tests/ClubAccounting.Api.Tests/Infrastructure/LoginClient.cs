using System.Net.Http.Json;
using ClubAccounting.Api.Authentication;

namespace ClubAccounting.Api.Tests.Infrastructure;

internal static class LoginClient
{
    public const string Url = "/api/auth/login";

    public static Task<HttpResponseMessage> PostLoginAsync(this HttpClient client, string username, string password)
    {
        return client.PostAsJsonAsync(Url, new LoginRequest(username, password));
    }

    public static async Task<LoginResponse> LoginAsync(this HttpClient client, string username, string password)
    {
        var response = await client.PostLoginAsync(username, password);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
    }
}
