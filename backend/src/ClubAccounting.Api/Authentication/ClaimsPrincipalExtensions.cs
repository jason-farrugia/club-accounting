using System.Globalization;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ClubAccounting.Api.Authentication;

public static class ClaimsPrincipalExtensions
{
    /// <returns>The user id from the access token, or <see langword="null"/> when there is none.</returns>
    public static long? GetUserId(this ClaimsPrincipal principal)
    {
        var subject = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return long.TryParse(subject, NumberStyles.None, CultureInfo.InvariantCulture, out var userId)
            ? userId
            : null;
    }
}
