using System.Net.Http.Headers;
using System.Net.Http.Json;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Api.Users;

namespace ClubAccounting.Api.Tests.Users;

/// <summary>Calls the user endpoints for the tests.</summary>
internal static class UserApi
{
    public const string Url = "/api/users";
    public const string Password = "Secret-pass1";

    public static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3];
    public static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 4];

    public static async Task<HttpClient> SignInAsync(this ApiFactory factory, string username, string password)
    {
        var client = factory.CreateClient();
        var login = await client.LoginAsync(username, password);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);

        return client;
    }

    public static Task<HttpResponseMessage> PostUserAsync(
        this HttpClient client,
        string username,
        string? email = null,
        string firstName = "First",
        string lastName = "Last",
        long[]? roleIds = null,
        long[]? departmentIds = null)
    {
        return client.PostAsJsonAsync(
            Url,
            new CreateUserRequest(
                username,
                firstName,
                lastName,
                email ?? $"{username}@club.org",
                Password,
                roleIds,
                departmentIds));
    }

    public static async Task<UserResponse> CreateUserAsync(
        this HttpClient client,
        string username,
        params long[] roleIds)
    {
        var response = await client.PostUserAsync(username, roleIds: roleIds);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<UserResponse>())!;
    }

    public static Task<HttpResponseMessage> PutUserAsync(
        this HttpClient client,
        UserResponse user,
        string? username = null,
        string? email = null,
        string? password = null,
        long[]? roleIds = null,
        long[]? departmentIds = null)
    {
        return client.PutAsJsonAsync(
            $"{Url}/{user.Id}",
            new UpdateUserRequest(
                username ?? user.Username,
                user.FirstName ?? "First",
                user.LastName ?? "Last",
                email ?? user.Email ?? $"{user.Username}@club.org",
                password,
                roleIds ?? [.. user.Roles.Select(role => role.Id)],
                departmentIds ?? [.. user.DepartmentIds],
                user.Version));
    }

    public static Task<HttpResponseMessage> PutPhotoAsync(this HttpClient client, long id, byte[] content)
    {
        var body = new ByteArrayContent(content);
        body.Headers.ContentType = new MediaTypeHeaderValue("image/png");

        return client.PutAsync($"{Url}/{id}/photo", body);
    }
}
