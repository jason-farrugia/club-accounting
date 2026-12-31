using Ardalis.GuardClauses;
using ClubAccounting.Domain.Base;

namespace ClubAccounting.Domain.Entities;

/// <summary>The profile photo of a user. Kept apart from <see cref="User"/>, so reading users loads no images.</summary>
public class UserPhoto : AuditableEntity
{
    public const int MaxBytes = 2 * 1024 * 1024;
    public const int ContentTypeMaxLength = 20;

    public UserPhoto(long userId, byte[] content)
    {
        UserId = Guard.Against.NegativeOrZero(userId);
        SetContent(content);
    }

    private UserPhoto()
    {
    }

    public long UserId { get; private set; }

    public string ContentType { get; private set; } = null!;

    public byte[] Content { get; private set; } = null!;

    private static ReadOnlySpan<byte> PngSignature => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private static ReadOnlySpan<byte> JpegSignature => [0xFF, 0xD8, 0xFF];

    /// <summary>Whether the content is a JPEG or PNG image of at most <see cref="MaxBytes"/>.</summary>
    public static bool Accepts(ReadOnlySpan<byte> content)
    {
        return content.Length <= MaxBytes && ContentTypeOf(content) is not null;
    }

    public void SetContent(byte[] content)
    {
        Guard.Against.Null(content);

        if (!Accepts(content))
        {
            throw new ArgumentException("The content is not an accepted photo.", nameof(content));
        }

        Content = content;
        ContentType = ContentTypeOf(content)!;
    }

    private static string? ContentTypeOf(ReadOnlySpan<byte> content)
    {
        if (content.StartsWith(PngSignature))
        {
            return "image/png";
        }

        return content.StartsWith(JpegSignature) ? "image/jpeg" : null;
    }
}
