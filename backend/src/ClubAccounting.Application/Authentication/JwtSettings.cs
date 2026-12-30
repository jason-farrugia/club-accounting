namespace ClubAccounting.Application.Authentication;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public const string Issuer = "ClubAccounting";

    public const string Audience = "ClubAccounting";

    public string SigningKey { get; set; } = string.Empty;

    public TimeSpan AccessTokenLifetime { get; set; } = TimeSpan.FromMinutes(15);

    public TimeSpan RefreshTokenLifetime { get; set; } = TimeSpan.FromDays(7);
}
