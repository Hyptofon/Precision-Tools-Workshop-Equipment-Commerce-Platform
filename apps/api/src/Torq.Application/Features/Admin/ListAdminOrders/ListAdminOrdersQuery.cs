using MediatR;
using Torq.Application.Features.Admin.Dtos;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Admin.ListAdminOrders;

/// <summary>Query returning a paginated list of all customer orders, optionally filtered by status.</summary>
public sealed record ListAdminOrdersQuery(
    string? Status,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResultDto<AdminOrderSummaryDto>>;
