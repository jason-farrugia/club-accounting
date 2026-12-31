using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Users;

public class UserPhotoTests
{
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    [Fact]
    public void The_type_comes_from_the_content()
    {
        var photo = new UserPhoto(1, Jpeg);
        Assert.Equal("image/jpeg", photo.ContentType);

        photo.SetContent(Png);
        Assert.Equal("image/png", photo.ContentType);
    }

    [Theory]
    [InlineData("")]
    [InlineData("GIF89a")]
    [InlineData("<svg></svg>")]
    public void Other_content_is_refused(string content)
    {
        var bytes = System.Text.Encoding.ASCII.GetBytes(content);

        Assert.False(UserPhoto.Accepts(bytes));
        Assert.Throws<ArgumentException>(() => new UserPhoto(1, bytes));
    }

    [Theory]
    [InlineData(2 * 1024 * 1024, true)]
    [InlineData((2 * 1024 * 1024) + 1, false)]
    public void The_size_is_limited_to_2_MB(int length, bool accepted)
    {
        var content = new byte[length];
        Jpeg.CopyTo(content, 0);

        Assert.Equal(accepted, UserPhoto.Accepts(content));
    }
}
