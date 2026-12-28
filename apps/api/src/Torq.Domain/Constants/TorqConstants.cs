namespace Torq.Domain.Constants;

public static class TorqErrorCodes
{
    public const string ValidationError = "VALIDATION_ERROR";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string Forbidden = "FORBIDDEN";
    public const string ResourceNotFound = "RESOURCE_NOT_FOUND";
    public const string InsufficientStock = "INSUFFICIENT_STOCK";
    public const string ConcurrencyConflict = "CONCURRENCY_CONFLICT";
    public const string EmailAlreadyExists = "EMAIL_ALREADY_EXISTS";
    public const string IdempotencyKeyMissing = "IDEMPOTENCY_KEY_MISSING";
    public const string IdempotencyPayloadMismatch = "IDEMPOTENCY_PAYLOAD_MISMATCH";
    public const string RateLimitExceeded = "RATE_LIMIT_EXCEEDED";
    public const string PaymentGatewayError = "PAYMENT_GATEWAY_ERROR";
    public const string InternalError = "INTERNAL_ERROR";
    public const string ServiceUnavailable = "SERVICE_UNAVAILABLE";
}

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
