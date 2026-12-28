namespace Torq.Application.Common.Interfaces;

public enum CacheLookupStatus
{
    Hit,
    Miss,
    Bypass
}

public sealed record CacheReadResult<T>(T? Value, CacheLookupStatus Status);

/// <summary>Cache-aside abstraction with graceful degradation (<see cref="CacheLookupStatus.Bypass"/>).</summary>
public interface ICacheService
{
    Task<CacheReadResult<T>> GetAsync<T>(string key, CancellationToken cancellationToken = default);
    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default);
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
    Task<long> GetCatalogVersionAsync(CancellationToken cancellationToken = default);
    Task<long> IncrementCatalogVersionAsync(CancellationToken cancellationToken = default);
    Task FlushAllAsync(CancellationToken cancellationToken = default);
    Task<bool> PingAsync(CancellationToken cancellationToken = default);
}

public interface ITestStateResetter
{
    Task ResetAsync(CancellationToken cancellationToken = default);
}

public sealed class FaultInjectionOptions
{
    public bool SkipRedisInvalidation { get; set; }
    public bool DisableOrderOwnership { get; set; }
    public bool AllowNegativeStock { get; set; }
    public bool BreakProductAltAndContrast { get; set; }
    public bool PaymentGateway500 { get; set; }
}
