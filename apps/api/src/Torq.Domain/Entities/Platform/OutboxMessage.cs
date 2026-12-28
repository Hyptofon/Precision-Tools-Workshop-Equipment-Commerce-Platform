using Torq.Domain.Enums;

namespace Torq.Domain.Entities;

/// <summary>Transactional outbox entry persisted atomically with order mutations for reliable async delivery.</summary>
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
