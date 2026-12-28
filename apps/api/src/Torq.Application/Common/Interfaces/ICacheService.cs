namespace Torq.Application.Common.Interfaces;

/// <summary>
/// Cache-aside abstraction with graceful degradation (<see cref="CacheLookupStatus.Bypass"/>)
/// when Redis is unreachable or exceeds the per-operation timeout.
/// </summary>
public interface ICacheService
{
    /// <summary>Attempts to read and deserialize a cached value by key.</summary>
    /// <param name="key">Fully qualified Redis key (built via <see cref="Torq.Domain.Constants.TorqCacheKeys"/>).</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns><see cref="CacheLookupStatus.Hit"/> with value, <see cref="CacheLookupStatus.Miss"/>, or <see cref="CacheLookupStatus.Bypass"/> on failure.</returns>
    Task<CacheReadResult<T>> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    /// <summary>Stores a serialized value in Redis with the specified TTL; failures are logged and swallowed.</summary>
    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default);

    /// <summary>Removes a single key from Redis (used for targeted product-slug invalidation).</summary>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the current catalog cache namespace version (<c>torq:catalog:version</c>).
    /// Returns <c>0</c> if Redis is unavailable so callers fall back to PostgreSQL with <see cref="CacheLookupStatus.Bypass"/>.
    /// </summary>
    Task<long> GetCatalogVersionAsync(CancellationToken cancellationToken = default);

    /// <summary>Atomically increments <c>torq:catalog:version</c> in O(1) to invalidate all stale catalog list caches.</summary>
    Task<long> IncrementCatalogVersionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Flushes the active Redis database.
    /// <b>Warning:</b> requires <c>AllowAdmin = true</c>, which is enabled exclusively in <c>Testing</c>;
    /// calling this outside <c>Testing</c> throws a Redis command exception.
    /// </summary>
    Task FlushAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Checks Redis connectivity for the <c>/health/ready</c> probe.</summary>
    Task<bool> PingAsync(CancellationToken cancellationToken = default);
}
