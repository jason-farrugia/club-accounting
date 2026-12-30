using System.Security.Cryptography;
using ClubAccounting.Application.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace ClubAccounting.Infrastructure.Authentication;

public class JwtSettingsSetup(IConfiguration configuration, bool isDevelopment) : IConfigureOptions<JwtSettings>
{
    public void Configure(JwtSettings options)
    {
        configuration.GetSection(JwtSettings.SectionName).Bind(options);

        if (isDevelopment && string.IsNullOrWhiteSpace(options.SigningKey))
        {
            // Temporary key: tokens stop working when the application restarts.
            options.SigningKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }
    }
}
