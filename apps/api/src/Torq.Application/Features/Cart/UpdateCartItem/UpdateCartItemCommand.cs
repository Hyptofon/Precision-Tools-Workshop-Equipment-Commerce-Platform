using MediatR;
using Torq.Application.Features.Cart.Dtos;

namespace Torq.Application.Features.Cart.UpdateCartItem;

/// <summary>Updates the quantity of an existing cart line item.</summary>
public sealed record UpdateCartItemCommand(Guid UserId, Guid ItemId, int Quantity) : IRequest<CartDto>;
