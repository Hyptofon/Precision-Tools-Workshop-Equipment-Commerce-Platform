using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Orders.Dtos;

namespace Torq.Application.Features.Orders.GetOrderById;

public sealed class GetOrderByIdQueryHandler(IOrderService orderService)
    : IRequestHandler<GetOrderByIdQuery, OrderDetailDto>
{
    public Task<OrderDetailDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken) =>
        orderService.GetOrderByIdAsync(request.UserId, request.IsAdmin, request.OrderId, cancellationToken);
}
