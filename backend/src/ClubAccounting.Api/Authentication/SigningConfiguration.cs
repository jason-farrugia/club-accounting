using System.Security.Cryptography;
using ClubAccounting.Infrastructure.Authentication;
using Microsoft.Extensions.Options;

namespace ClubAccounting.Api.Authentication;

internal static class SigningConfiguration
{
    public static void AddSigningSettings(this IServiceCollection services)
    {
        services.AddOptions<TokenSettings>()
            .Configure<IConfiguration, IHostEnvironment>((settings, config, environment) =>
            {
                var key = config["Jwt:SigningKey"];
                if (string.IsNullOrEmpty(key))
                {
                    if (environment.IsDevelopment())
                    {
                        settings.SigningKey = RandomNumberGenerator.GetBytes(32);
                    }
                    return;
                }

                var bytes = new byte[key.Length];
                if (Convert.TryFromBase64String(key, bytes, out var length))
                {
                    settings.SigningKey = bytes[..length];
                }
            })
            .Validate(settings => settings.SigningKey.Length >= 32,
                "Jwt:SigningKey is required and must be Base64 encoding of at least 32 random bytes.")
            .ValidateOnStart();
        services.AddSingleton(provider => provider.GetRequiredService<IOptionsMonitor<TokenSettings>>().CurrentValue);
    }
}
