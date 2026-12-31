using System.Text;
using ClubAccounting.Application.Authentication;
using Microsoft.Extensions.Options;

namespace ClubAccounting.Infrastructure.Authentication;

public class JwtSettingsValidator : IValidateOptions<JwtSettings>
{
    // HS256 needs a key at least as long as its 256-bit output.
    private const int MinimumKeyBytes = 32;

    public ValidateOptionsResult Validate(string? name, JwtSettings options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.SigningKey))
        {
            failures.Add("The signing key Jwt:SigningKey is not configured.");
        }
        else if (Encoding.UTF8.GetByteCount(options.SigningKey) < MinimumKeyBytes)
        {
            failures.Add($"The signing key Jwt:SigningKey is too short; it needs at least {MinimumKeyBytes} bytes.");
        }

        if (options.AccessTokenLifetime < TimeSpan.FromSeconds(1))
        {
            failures.Add("Jwt:AccessTokenLifetime must be at least one second.");
        }

        if (options.RefreshTokenLifetime <= TimeSpan.Zero)
        {
            failures.Add("Jwt:RefreshTokenLifetime must be positive.");
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
