using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Auth;

public sealed class UnauthorizedException(string message = "Authentication is required.")
    : TorqApplicationException(message, TorqErrorCodes.Unauthorized)
{
    public static UnauthorizedException InvalidCredentials() =>
        new("Invalid email or password.");

    public static UnauthorizedException InvalidAccessToken() =>
        new("Invalid access token.");

    public static UnauthorizedException UserNotFound() =>
        new("User account not found.");

    public static UnauthorizedException RefreshTokenMissing() =>
        new("Refresh token is missing.");

    public static UnauthorizedException RefreshTokenInvalid() =>
        new("Refresh token is invalid.");

    public static UnauthorizedException RefreshTokenExpired() =>
        new("Refresh token has expired.");

    public static UnauthorizedException RefreshTokenReuseDetected() =>
        new("Refresh token reuse detected. Session revoked.");
}
