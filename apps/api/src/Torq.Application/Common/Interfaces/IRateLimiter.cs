namespace Torq.Application.Common.Interfaces;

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
