using Torq.Application.Features.Admin.Dtos;

namespace Torq.WebApi.Contracts.Admin;

/// <summary>Maps Admin application DTOs to HTTP response contracts.</summary>
public static class AdminMappings
{
    public static AdminOrderSummaryResponse ToResponse(this AdminOrderSummaryDto dto) =>
        new(
            dto.Id,
            dto.OrderNumber,
            dto.UserId,
            dto.CustomerEmail,
            dto.Status,
            dto.TotalAmount,
            dto.Currency,
            dto.ItemCount,
            dto.CreatedAt,
            dto.UpdatedAt);

    public static AuditEventResponse ToResponse(this AuditEventDto dto) =>
        new(
            dto.Id,
            dto.ActorUserId,
            dto.Action,
            dto.EntityType,
            dto.EntityId,
            dto.DiffJson,
            dto.TraceId,
            dto.CreatedAt);
}
