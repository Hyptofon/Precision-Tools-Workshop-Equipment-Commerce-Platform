using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Torq.Application.Common.Exceptions.Auth;

namespace Torq.WebApi.Auth;

/// <summary>Extracts the authenticated user identifier from JWT claims.</summary>
public static class ClaimsPrincipalExtensions
{
    public static Guid GetRequiredUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(sub, out var userId)
            ? userId
            : throw UnauthorizedException.InvalidAccessToken();
    }

    /// <summary>Returns <c>true</c> when the authenticated principal carries the <c>admin</c> role claim.</summary>
    public static bool IsAdmin(this ClaimsPrincipal user) =>
        string.Equals(user.FindFirstValue("role") ?? user.FindFirstValue(ClaimTypes.Role), "admin", StringComparison.OrdinalIgnoreCase);
}
