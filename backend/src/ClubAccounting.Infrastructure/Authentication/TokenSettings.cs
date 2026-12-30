namespace ClubAccounting.Infrastructure.Authentication;

public sealed class TokenSettings
{
    public const string Issuer = "ClubAccounting.Api";
    public const string Audience = "ClubAccounting.Client";
    public byte[] SigningKey { get; set; } = [];
}
