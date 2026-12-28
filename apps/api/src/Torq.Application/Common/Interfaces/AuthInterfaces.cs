using Torq.Domain.Entities;

namespace Torq.Application.Common.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

/// <summary>Issues signed JWT access tokens and cryptographically random opaque refresh tokens.</summary>
public interface IAuthTokenService
{
    (string AccessToken, DateTimeOffset ExpiresAt) CreateAccessToken(User user);
    string GenerateRefreshToken();
    string HashRefreshToken(string rawToken);
}

public interface IAuthRepository
{
    Task<User?> GetUserByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task AddUserAsync(User user, CancellationToken cancellationToken = default);
    Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task RevokeTokenFamilyAsync(Guid tokenFamilyId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public sealed record RateLimitResult(bool Allowed, int RetryAfterSeconds);

/// <summary>Sliding-window rate limiter protecting auth and checkout endpoints.</summary>
public interface IRateLimiter
{
    Task<RateLimitResult> CheckAsync(
        string bucket,
        string identity,
        int maxRequests,
        TimeSpan window,
        CancellationToken cancellationToken = default);
}
