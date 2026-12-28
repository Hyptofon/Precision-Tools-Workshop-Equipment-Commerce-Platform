namespace Torq.WebApi.Auth;

/// <summary>Manages reading, writing, and clearing the <c>HttpOnly; SameSite=Lax</c> refresh-token cookie.</summary>
public sealed class AuthCookieService(IHostEnvironment environment)
{
    public const string RefreshCookieName = "torq_refresh_token";

    public string? GetRefreshToken(HttpRequest request, string? fallbackBodyToken) =>
        request.Cookies.TryGetValue(RefreshCookieName, out var cookieToken) &&
        !string.IsNullOrWhiteSpace(cookieToken)
            ? cookieToken
            : fallbackBodyToken;

    public void SetRefreshCookie(HttpResponse response, string rawRefreshToken, DateTimeOffset expiresAt) =>
        response.Cookies.Append(RefreshCookieName, rawRefreshToken, BuildOptions(expiresAt));

    public void DeleteRefreshCookie(HttpResponse response) =>
        response.Cookies.Delete(RefreshCookieName, BuildOptions(DateTimeOffset.UtcNow.AddDays(-1)));

    private CookieOptions BuildOptions(DateTimeOffset expiresAt) => new()
    {
        HttpOnly = true,
        Secure = !environment.IsDevelopment() && !environment.IsEnvironment("Testing"),
        SameSite = SameSiteMode.Lax,
        Expires = expiresAt,
        Path = "/api/v1/auth"
    };
}
