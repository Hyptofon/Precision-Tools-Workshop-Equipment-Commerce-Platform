using MediatR;
using Torq.Application.Features.Orders.Dtos;

namespace Torq.Application.Features.Orders.GetOrderById;

/// <summary>Returns order details enforcing ownership or admin role.</summary>
public sealed record GetOrderByIdQuery(Guid UserId, bool IsAdmin, Guid OrderId) : IRequest<OrderDetailDto>;
