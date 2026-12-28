using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Auth;

/// <summary>Thrown when authentication fails or a presented access/refresh token is invalid or compromised.</summary>
public sealed class UnauthorizedException(
    string message = "Authentication is required.",
    string errorCode = TorqErrorCodes.Unauthorized)
    : TorqApplicationException(message, errorCode)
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

    /// <summary>
    /// Raised when a previously revoked refresh token is presented again; carries
    /// <see cref="TorqErrorCodes.RefreshTokenReused"/> so clients can force a full re-login.
    /// </summary>
    public static UnauthorizedException RefreshTokenReuseDetected() =>
        new("Refresh token reuse detected. Session revoked.", TorqErrorCodes.RefreshTokenReused);
}
