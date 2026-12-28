namespace Torq.Domain.Entities;

/// <summary>Stored checkout response keyed by <c>Idempotency-Key</c> to prevent duplicate orders on retries.</summary>
public sealed class IdempotencyRecord
{
    public string Key { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public string RequestHash { get; private set; } = string.Empty;
    public int ResponseStatusCode { get; private set; }
    public string ResponseBodyJson { get; private set; } = "{}";
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }

    private IdempotencyRecord() { }

    public static IdempotencyRecord Create(
        string key,
        Guid userId,
        string requestHash,
        int responseStatusCode,
        string responseBodyJson,
        TimeSpan? ttl = null)
    {
        var now = DateTimeOffset.UtcNow;
        return new IdempotencyRecord
        {
            Key = key,
            UserId = userId,
            RequestHash = requestHash,
            ResponseStatusCode = responseStatusCode,
            ResponseBodyJson = responseBodyJson,
            CreatedAt = now,
            ExpiresAt = now.Add(ttl ?? TimeSpan.FromHours(24))
        };
    }
}
