using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Admin.Dtos;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Domain.Enums;

namespace Torq.Application.Features.Admin.ListAdminOrders;

public sealed class ListAdminOrdersQueryHandler(IAdminService adminService)
    : IRequestHandler<ListAdminOrdersQuery, PagedResultDto<AdminOrderSummaryDto>>
{
    public Task<PagedResultDto<AdminOrderSummaryDto>> Handle(
        ListAdminOrdersQuery request,
        CancellationToken cancellationToken)
    {
        OrderStatus? parsed = null;
        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<OrderStatus>(request.Status, ignoreCase: true, out var status))
        {
            parsed = status;
        }

        return adminService.ListOrdersAsync(parsed, request.Page, request.PageSize, cancellationToken);
    }
}
