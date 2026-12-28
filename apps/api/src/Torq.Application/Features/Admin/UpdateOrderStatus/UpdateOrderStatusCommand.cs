using MediatR;
using Torq.Application.Features.Admin.Dtos;

namespace Torq.Application.Features.Admin.UpdateOrderStatus;

/// <summary>Command to transition an order status via the domain state machine.</summary>
public sealed record UpdateOrderStatusCommand(
    Guid ActorUserId,
    string TraceId,
    Guid OrderId,
    string Status) : IRequest<AdminOrderSummaryDto>;
