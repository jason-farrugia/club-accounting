using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Api.Users;
using ClubAccounting.Domain.Entities;
using static ClubAccounting.Api.Tests.Users.UserApi;

namespace ClubAccounting.Api.Tests.Users;

public sealed class UserPhotoEndpointTests : IAsyncLifetime
{
    private readonly ApiFactory _factory = new();
    private HttpClient _client = null!;
    private UserResponse _user = null!;

    public async Task InitializeAsync()
    {
        _client = await _factory.SignInAsync("admin", "pass");
        _user = await _client.CreateUserAsync("jcarter");
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();

        return Task.CompletedTask;
    }

    private string PhotoUrl => $"{Url}/{_user.Id}/photo";

    [Fact]
    public async Task A_photo_is_uploaded_replaced_and_removed()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(PhotoUrl)).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutPhotoAsync(_user.Id, Jpeg)).StatusCode);
        await AssertPhotoAsync(Jpeg, "image/jpeg");

        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutPhotoAsync(_user.Id, Png)).StatusCode);
        await AssertPhotoAsync(Png, "image/png");

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(PhotoUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(PhotoUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(PhotoUrl)).StatusCode);
    }

    [Fact]
    public async Task The_largest_photo_is_accepted()
    {
        var content = new byte[UserPhoto.MaxBytes];
        Jpeg.CopyTo(content, 0);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutPhotoAsync(_user.Id, content)).StatusCode);
        await AssertPhotoAsync(content, "image/jpeg");
    }

    [Theory]
    [InlineData(100, false)]
    [InlineData(UserPhoto.MaxBytes + 1, true)]
    [InlineData(3 * UserPhoto.MaxBytes, true)]
    public async Task Wrong_content_and_too_large_files_are_refused_and_the_photo_is_kept(int length, bool jpeg)
    {
        (await _client.PutPhotoAsync(_user.Id, Png)).EnsureSuccessStatusCode();
        var content = new byte[length];

        if (jpeg)
        {
            Jpeg.CopyTo(content, 0);
        }

        var response = await _client.PutPhotoAsync(_user.Id, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal("Choose a JPEG or PNG image of at most 2 MB.", errors.GetProperty("photo")[0].GetString());
        await AssertPhotoAsync(Png, "image/png");
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task An_unknown_user_gets_404(string method)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), $"{Url}/99/photo");

        if (method == "PUT")
        {
            request.Content = new ByteArrayContent(Png);
        }

        Assert.Equal(HttpStatusCode.NotFound, (await _client.SendAsync(request)).StatusCode);
    }

    [Fact]
    public async Task A_user_without_ADMIN_reads_only_their_own_photo()
    {
        var admin = await _client.GetFromJsonAsync<JsonElement>("/api/auth/me");
        var adminId = admin.GetProperty("id").GetInt64();
        (await _client.PutPhotoAsync(_user.Id, Png)).EnsureSuccessStatusCode();
        (await _client.PutPhotoAsync(adminId, Jpeg)).EnsureSuccessStatusCode();
        var user = await _factory.SignInAsync("jcarter", Password);

        Assert.Equal(Png, await user.GetByteArrayAsync(PhotoUrl));
        Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync($"{Url}/{adminId}/photo")).StatusCode);
    }

    private async Task AssertPhotoAsync(byte[] content, string contentType)
    {
        var response = await _client.GetAsync(PhotoUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(contentType, response.Content.Headers.ContentType!.MediaType);
        Assert.Equal("no-store", response.Headers.CacheControl!.ToString());
        Assert.Equal(["nosniff"], response.Headers.GetValues("X-Content-Type-Options"));
        Assert.Equal(content, await response.Content.ReadAsByteArrayAsync());
    }
}
