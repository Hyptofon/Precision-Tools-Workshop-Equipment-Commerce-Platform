namespace Torq.Domain.Entities;

/// <summary>Immutable audit log entry capturing privileged administrative mutations and correlation trace ID.</summary>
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
