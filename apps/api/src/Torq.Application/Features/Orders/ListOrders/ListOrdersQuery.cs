using MediatR;
using Torq.Application.Features.Orders.Dtos;

namespace Torq.Application.Features.Orders.ListOrders;

/// <summary>Lists orders belonging to the authenticated customer.</summary>
public sealed record ListOrdersQuery(Guid UserId) : IRequest<IReadOnlyList<OrderSummaryDto>>;
