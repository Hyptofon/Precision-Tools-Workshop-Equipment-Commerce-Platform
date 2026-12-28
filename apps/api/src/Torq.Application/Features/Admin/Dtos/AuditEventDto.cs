namespace Torq.Application.Features.Admin.Dtos;

/// <summary>Immutable administrative audit log entry returned by the backoffice audit API.</summary>
public sealed record AuditEventDto(
    Guid Id,
    Guid ActorUserId,
    string Action,
    string EntityType,
    string EntityId,
    string DiffJson,
    string TraceId,
    DateTimeOffset CreatedAt);
