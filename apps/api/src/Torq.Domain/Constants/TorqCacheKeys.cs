namespace Torq.Domain.Constants;

/// <summary>Centralized Redis key builder preventing drift between cache reads and invalidations.</summary>
public static class TorqCacheKeys
{
    public const string CatalogVersion = "torq:catalog:version";

    public static string CatalogList(long version, string queryHash) =>
        $"torq:catalog:v{version}:list:{queryHash}";

    public static string CatalogFacets(long version) =>
        $"torq:catalog:facets:v{version}";

    public static string ProductBySlug(string slug) =>
        $"torq:product:slug:{slug.Trim().ToLowerInvariant()}";

    public static string RateLimit(string bucket, string identity) =>
        $"torq:ratelimit:{bucket}:{identity}";

    public static string IdempotencyLock(Guid userId, string key) =>
        $"torq:lock:idempotency:{userId}:{key}";
}
