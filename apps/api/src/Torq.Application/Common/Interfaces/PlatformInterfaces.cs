namespace Torq.Application.Common.Interfaces;

/// <summary>Outcome of a cache-aside lookup, surfaced via the <c>X-Cache</c> HTTP response header.</summary>
public enum CacheLookupStatus
{
    Hit,
    Miss,
    Bypass
}

/// <summary>Result wrapper combining an optional cached value with its lookup status.</summary>
public sealed record CacheReadResult<T>(T? Value, CacheLookupStatus Status);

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

/// <summary>
/// Resets PostgreSQL, Redis, and Mailpit to the deterministic QA seed state.
/// Registered in DI and mapped to <c>POST /api/v1/testing/reset</c> exclusively when <c>ASPNETCORE_ENVIRONMENT=Testing</c>.
/// </summary>
public interface ITestStateResetter
{
    /// <summary>Truncates tables, re-runs the deterministic seeder, flushes Redis, and clears Mailpit.</summary>
    Task ResetAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// QA fault-injection toggles bound from <c>QA_FAULT_*</c> environment variables.
/// Always forced to <c>false</c> outside <c>ASPNETCORE_ENVIRONMENT=Testing</c>.
/// </summary>
public sealed class FaultInjectionOptions
{
    /// <summary>Skips Redis cache invalidation on writes to verify stale-cache detection tests.</summary>
    public bool SkipRedisInvalidation { get; set; }

    /// <summary>Disables order-ownership checks to verify IDOR/BOLA security tests.</summary>
    public bool DisableOrderOwnership { get; set; }

    /// <summary>
    /// Bypasses the stock-sufficiency invariant normally enforced by
    /// <see cref="Torq.Domain.Entities.Product.DeductStock"/> to verify concurrency overselling tests.
    /// </summary>
    public bool AllowNegativeStock { get; set; }

    /// <summary>Omits image <c>alt</c> attributes and lowers CTA contrast to verify SEO, a11y, and visual tests.</summary>
    public bool BreakProductAltAndContrast { get; set; }

    /// <summary>Forces simulated payment gateway calls to return 502 to verify checkout rollback and cart preservation.</summary>
    public bool PaymentGateway500 { get; set; }
}
