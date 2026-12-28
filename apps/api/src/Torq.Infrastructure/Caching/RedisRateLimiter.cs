using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Constants;

namespace Torq.Infrastructure.Caching;

/// <summary>Redis-backed rate limiter with an in-memory fallback when Redis is unavailable.</summary>
public sealed class RedisRateLimiter(
    IConnectionMultiplexer redis,
    ILogger<RedisRateLimiter> logger) : IRateLimiter
{
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromMilliseconds(150);
    private readonly ConcurrentDictionary<string, (int Count, DateTimeOffset WindowEndsAt)> _fallback = new();

    public async Task<RateLimitResult> CheckAsync(
        string bucket,
        string identity,
        int maxRequests,
        TimeSpan window,
        CancellationToken cancellationToken = default)
    {
        var key = TorqCacheKeys.RateLimit(bucket, identity);
        try
        {
            var db = redis.GetDatabase();
            var count = await db.StringIncrementAsync(key).WaitAsync(OperationTimeout, cancellationToken);
            if (count == 1)
            {
                await db.KeyExpireAsync(key, window).WaitAsync(OperationTimeout, cancellationToken);
            }

            if (count > maxRequests)
            {
                var ttl = await db.KeyTimeToLiveAsync(key).WaitAsync(OperationTimeout, cancellationToken);
                var retryAfter = Math.Max(1, (int)Math.Ceiling((ttl ?? window).TotalSeconds));
                return new RateLimitResult(false, retryAfter);
            }

            return new RateLimitResult(true, 0);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or OperationCanceledException)
        {
            logger.LogWarning(ex, "event=ratelimit_inmemory_fallback bucket={Bucket}", bucket);
            return CheckInMemoryFallback(key, maxRequests, window);
        }
    }

    private RateLimitResult CheckInMemoryFallback(string key, int maxRequests, TimeSpan window)
    {
        var now = DateTimeOffset.UtcNow;
        var entry = _fallback.AddOrUpdate(
            key,
            _ => (1, now.Add(window)),
            (_, existing) => existing.WindowEndsAt <= now
                ? (1, now.Add(window))
                : (existing.Count + 1, existing.WindowEndsAt));

        if (entry.Count > maxRequests)
        {
            var retryAfter = Math.Max(1, (int)Math.Ceiling((entry.WindowEndsAt - now).TotalSeconds));
            return new RateLimitResult(false, retryAfter);
        }

        return new RateLimitResult(true, 0);
    }
}
