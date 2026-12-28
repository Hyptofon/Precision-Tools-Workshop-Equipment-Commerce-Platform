using MediatR;
using Torq.Application.Features.Cart.Dtos;

namespace Torq.Application.Features.Cart.GetCart;

/// <summary>Retrieves the authenticated user's cart with server-side totals.</summary>
public sealed record GetCartQuery(Guid UserId) : IRequest<CartDto>;
