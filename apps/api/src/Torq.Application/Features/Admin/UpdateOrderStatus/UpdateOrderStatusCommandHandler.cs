using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Admin.Dtos;
using Torq.Domain.Enums;

namespace Torq.Application.Features.Admin.UpdateOrderStatus;

public sealed class UpdateOrderStatusCommandHandler(IAdminService adminService)
    : IRequestHandler<UpdateOrderStatusCommand, AdminOrderSummaryDto>
{
    public Task<AdminOrderSummaryDto> Handle(
        UpdateOrderStatusCommand request,
        CancellationToken cancellationToken)
    {
        var newStatus = Enum.Parse<OrderStatus>(request.Status, ignoreCase: true);
        return adminService.UpdateOrderStatusAsync(
            request.ActorUserId,
            request.TraceId,
            request.OrderId,
            newStatus,
            cancellationToken);
    }
}
