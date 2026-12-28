namespace Torq.WebApi.Contracts;

/// <summary>Issued JWT session response; the refresh token is returned via <c>HttpOnly</c> cookie.</summary>
/// <param name="AccessToken">Short-lived HS256 JWT bearer token.</param>
/// <param name="AccessTokenExpiresAt">UTC expiration timestamp of <paramref name="AccessToken"/>.</param>
/// <param name="User">Authenticated user profile.</param>
public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    UserResponse User);
