namespace Torq.WebApi.Contracts.Admin;

/// <summary>Immutable administrative audit log entry returned by <c>GET /api/v1/admin/audit-logs</c>.</summary>
public sealed record AuditEventResponse(
    Guid Id,
    Guid ActorUserId,
    string Action,
    string EntityType,
    string EntityId,
    string DiffJson,
    string TraceId,
    DateTimeOffset CreatedAt);
