namespace Torq.WebApi.Contracts;

/// <summary>Optional request body when the refresh token is not supplied via the HttpOnly cookie.</summary>
/// <param name="RefreshToken">Opaque refresh token fallback for non-browser API clients.</param>
public sealed record RefreshRequest(string? RefreshToken = null);
