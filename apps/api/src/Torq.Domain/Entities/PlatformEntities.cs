using Torq.Domain.Enums;

namespace Torq.Domain.Entities;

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

public sealed class OutboxMessage
{
    public Guid Id { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string PayloadJson { get; private set; } = "{}";
    public OutboxMessageStatus Status { get; private set; }
    public int AttemptCount { get; private set; }
    public string? LastError { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }

    private OutboxMessage() { }

    public static OutboxMessage Create(string eventType, string payloadJson) => new()
    {
        Id = Guid.CreateVersion7(),
        EventType = eventType,
        PayloadJson = payloadJson,
        Status = OutboxMessageStatus.Pending,
        AttemptCount = 0,
        CreatedAt = DateTimeOffset.UtcNow
    };

    public void MarkProcessed()
    {
        Status = OutboxMessageStatus.Processed;
        ProcessedAt = DateTimeOffset.UtcNow;
        LastError = null;
    }

    public void RecordFailure(string error, int maxAttempts = 5)
    {
        AttemptCount++;
        LastError = error;
        if (AttemptCount >= maxAttempts)
        {
            Status = OutboxMessageStatus.Failed;
        }
    }
}

public sealed class AuditEvent
{
    public Guid Id { get; private set; }
    public Guid ActorUserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public string EntityId { get; private set; } = string.Empty;
    public string DiffJson { get; private set; } = "{}";
    public string TraceId { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private AuditEvent() { }

    public static AuditEvent Create(
        Guid actorUserId,
        string action,
        string entityType,
        string entityId,
        string diffJson,
        string traceId) => new()
    {
        Id = Guid.CreateVersion7(),
        ActorUserId = actorUserId,
        Action = action,
        EntityType = entityType,
        EntityId = entityId,
        DiffJson = diffJson,
        TraceId = traceId,
        CreatedAt = DateTimeOffset.UtcNow
    };
}
