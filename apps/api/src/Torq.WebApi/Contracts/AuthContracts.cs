namespace Torq.WebApi.Contracts;

/// <summary>Request payload for self-registration. Client-supplied roles are ignored.</summary>
/// <param name="Email">Valid email address with a domain TLD (max 255 chars).</param>
/// <param name="Password">8–128 chars with uppercase, lowercase, digit, and special character.</param>
/// <param name="FullName">Customer full name (2–150 non-space chars).</param>
public sealed record RegisterRequest(string Email, string Password, string FullName);

/// <summary>Request payload for email/password authentication.</summary>
/// <param name="Email">Registered account email address.</param>
/// <param name="Password">Account password.</param>
public sealed record LoginRequest(string Email, string Password);

/// <summary>Optional request body when the refresh token is not supplied via the HttpOnly cookie.</summary>
/// <param name="RefreshToken">Opaque refresh token fallback for non-browser API clients.</param>
public sealed record RefreshRequest(string? RefreshToken = null);

/// <summary>Issued JWT session response; the refresh token is returned via <c>HttpOnly</c> cookie.</summary>
/// <param name="AccessToken">Short-lived HS256 JWT bearer token.</param>
/// <param name="AccessTokenExpiresAt">UTC expiration timestamp of <paramref name="AccessToken"/>.</param>
/// <param name="User">Authenticated user profile.</param>
public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    UserResponse User);

/// <summary>Public representation of an authenticated user account.</summary>
public sealed record UserResponse(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    DateTimeOffset CreatedAt);
