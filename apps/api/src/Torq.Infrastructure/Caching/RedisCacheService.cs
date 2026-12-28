using System.Text.Json;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Constants;

namespace Torq.Infrastructure.Caching;

/// <summary>
/// Redis implementation of <see cref="ICacheService"/> with a per-operation timeout (<c>150 ms</c>)
/// so transient Redis failures degrade gracefully to PostgreSQL (<see cref="CacheLookupStatus.Bypass"/>).
/// </summary>
public sealed class RedisCacheService(
    IConnectionMultiplexer redis,
    ILogger<RedisCacheService> logger) : ICacheService
{
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromMilliseconds(150);
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<CacheReadResult<T>> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = redis.GetDatabase();
            var value = await db.StringGetAsync(key).WaitAsync(OperationTimeout, cancellationToken);
            if (!value.HasValue)
            {
                return new CacheReadResult<T>(default, CacheLookupStatus.Miss);
            }

            var deserialized = JsonSerializer.Deserialize<T>(value.ToString(), SerializerOptions);
            return new CacheReadResult<T>(deserialized, CacheLookupStatus.Hit);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or OperationCanceledException)
        {
            logger.LogWarning(ex, "event=redis_cache_bypass operation=get key={CacheKey}", key);
            return new CacheReadResult<T>(default, CacheLookupStatus.Bypass);
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = redis.GetDatabase();
            var payload = JsonSerializer.Serialize(value, SerializerOptions);
            await db.StringSetAsync(key, payload, ttl).WaitAsync(OperationTimeout, cancellationToken);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or OperationCanceledException)
        {
            logger.LogWarning(ex, "event=redis_cache_bypass operation=set key={CacheKey}", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = redis.GetDatabase();
            await db.KeyDeleteAsync(key).WaitAsync(OperationTimeout, cancellationToken);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or OperationCanceledException)
        {
            logger.LogWarning(ex, "event=redis_cache_bypass operation=remove key={CacheKey}", key);
        }
    }

    public async Task<long> GetCatalogVersionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var db = redis.GetDatabase();
            var val = await db.StringGetAsync(TorqCacheKeys.CatalogVersion).WaitAsync(OperationTimeout, cancellationToken);
            if (val.HasValue && long.TryParse(val.ToString(), out var parsed))
            {
                return parsed;
            }

            await db.StringSetAsync(TorqCacheKeys.CatalogVersion, "1", when: When.NotExists)
                .WaitAsync(OperationTimeout, cancellationToken);
            return 1;
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or OperationCanceledException)
        {
            logger.LogWarning(ex, "event=redis_cache_bypass operation=get_catalog_version");
            return 0;
        }
    }

    public async Task<long> IncrementCatalogVersionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var db = redis.GetDatabase();
            return await db.StringIncrementAsync(TorqCacheKeys.CatalogVersion)
                .WaitAsync(OperationTimeout, cancellationToken);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or OperationCanceledException)
        {
            logger.LogWarning(ex, "event=redis_cache_bypass operation=incr_catalog_version");
            return 0;
        }
    }

    public async Task FlushAllAsync(CancellationToken cancellationToken = default)
    {
        foreach (var endpoint in redis.GetEndPoints())
        {
            var server = redis.GetServer(endpoint);
            if (!server.IsReplica)
            {
                await server.FlushDatabaseAsync().WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);
            }
        }
    }

    public async Task<bool> PingAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var db = redis.GetDatabase();
            await db.PingAsync().WaitAsync(TimeSpan.FromSeconds(2), cancellationToken);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
