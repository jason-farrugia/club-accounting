using System.Net;
using System.Net.Http.Json;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Api.Users;
using Microsoft.EntityFrameworkCore;
using static ClubAccounting.Api.Tests.Users.UserApi;

namespace ClubAccounting.Api.Tests.Users;

public sealed class UserAccessTests : IAsyncLifetime
{
    private readonly ApiFactory _factory = new();
    private HttpClient _administrator = null!;
    private UserResponse _target = null!;

    public async Task InitializeAsync()
    {
        _administrator = await _factory.SignInAsync("admin", "pass");
        _target = await _administrator.CreateUserAsync("target");
        (await _administrator.PutPhotoAsync(_target.Id, Png)).EnsureSuccessStatusCode();
        await _administrator.CreateUserAsync("plain");
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();

        return Task.CompletedTask;
    }

    public static TheoryData<string, string> Endpoints => new()
    {
        { "GET", "" },
        { "GET", "/{id}" },
        { "POST", "" },
        { "PUT", "/{id}" },
        { "POST", "/{id}/deactivate" },
        { "POST", "/{id}/reactivate" },
        { "GET", "/{id}/photo" },
        { "PUT", "/{id}/photo" },
        { "DELETE", "/{id}/photo" },
    };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Without_a_token_the_answer_is_401_and_nothing_changes(string method, string path)
    {
        var response = await _factory.CreateClient().SendAsync(Request(method, path));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        await AssertUnchangedAsync();
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Without_ADMIN_the_answer_is_403_and_nothing_changes(string method, string path)
    {
        var plain = await _factory.SignInAsync("plain", Password);

        var response = await plain.SendAsync(Request(method, path));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        await AssertUnchangedAsync();
    }

    [Fact]
    public async Task The_token_of_a_deactivated_user_gets_401_until_the_user_is_reactivated()
    {
        var target = await _factory.SignInAsync("target", Password);

        (await _administrator.PostAsync($"{Url}/{_target.Id}/deactivate", null)).EnsureSuccessStatusCode();

        foreach (var url in new[]
        {
            "/api/auth/me",
            "/api/roles",
            $"{Url}/{_target.Id}/photo",
            ProtectedEndpointStartupFilter.Path,
        })
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await target.GetAsync(url)).StatusCode);
        }

        (await _administrator.PostAsync($"{Url}/{_target.Id}/reactivate", null)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, (await target.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task An_inactive_user_gets_the_same_answer_as_for_a_wrong_password()
    {
        (await _administrator.PostAsync($"{Url}/{_target.Id}/deactivate", null)).EnsureSuccessStatusCode();
        var client = _factory.CreateClient();

        var inactive = await client.PostLoginAsync("target", Password);
        var wrong = await client.PostLoginAsync("plain", "wrong");

        Assert.Equal(HttpStatusCode.Forbidden, inactive.StatusCode);
        Assert.Equal(await BodyAsync(wrong), await BodyAsync(inactive));
    }

    private static async Task<string> BodyAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();

        // The trace id differs between any two requests.
        body!.Remove("traceId");

        return string.Join(';', body.Select(pair => $"{pair.Key}={pair.Value}"));
    }

    private HttpRequestMessage Request(string method, string path)
    {
        var request = new HttpRequestMessage(
            new HttpMethod(method),
            Url + path.Replace("{id}", _target.Id.ToString()));

        if (method == "PUT" && path.EndsWith("photo"))
        {
            request.Content = new ByteArrayContent(Jpeg);
        }
        else if (method is "PUT" || (method == "POST" && path.Length == 0))
        {
            request.Content = JsonContent.Create(
                new UpdateUserRequest("intruder", "f", "l", "i@club.org", Password, [], [], _target.Version));
        }

        return request;
    }

    private async Task AssertUnchangedAsync()
    {
        var users = await _factory.QueryAsync(db => db.Users.OrderBy(user => user.Id).ToListAsync());

        Assert.Equal(["admin", "target", "plain"], users.Select(user => user.Username));
        Assert.All(users, user => Assert.True(user.IsActive));
        Assert.Equal(Png, await _factory.QueryAsync(db => db.UserPhotos.Select(photo => photo.Content).SingleAsync()));
    }
}
