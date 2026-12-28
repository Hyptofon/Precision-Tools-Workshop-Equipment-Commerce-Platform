using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Orders.Dtos;

namespace Torq.Application.Features.Orders.ListOrders;

public sealed class ListOrdersQueryHandler(IOrderService orderService)
    : IRequestHandler<ListOrdersQuery, IReadOnlyList<OrderSummaryDto>>
{
    public Task<IReadOnlyList<OrderSummaryDto>> Handle(ListOrdersQuery request, CancellationToken cancellationToken) =>
        orderService.ListUserOrdersAsync(request.UserId, cancellationToken);
}
