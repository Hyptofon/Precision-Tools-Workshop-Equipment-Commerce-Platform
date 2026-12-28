using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

public sealed class UnauthorizedAccessDomainException(string message = "Authentication is required.")
    : TorqDomainException(message, TorqErrorCodes.Unauthorized, 401)
{
    public static UnauthorizedAccessDomainException InvalidCredentials() =>
        new("Invalid email or password.");

    public static UnauthorizedAccessDomainException InvalidAccessToken() =>
        new("Invalid access token.");

    public static UnauthorizedAccessDomainException UserNotFound() =>
        new("User account not found.");

    public static UnauthorizedAccessDomainException RefreshTokenMissing() =>
        new("Refresh token is missing.");

    public static UnauthorizedAccessDomainException RefreshTokenInvalid() =>
        new("Refresh token is invalid.");

    public static UnauthorizedAccessDomainException RefreshTokenExpired() =>
        new("Refresh token has expired.");

    public static UnauthorizedAccessDomainException RefreshTokenReuseDetected() =>
        new("Refresh token reuse detected. Session revoked.");
}
