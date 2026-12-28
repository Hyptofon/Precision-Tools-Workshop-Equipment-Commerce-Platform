using MediatR;
using Torq.Application.Features.Cart.Dtos;

namespace Torq.Application.Features.Cart.AddCartItem;

/// <summary>Adds a product quantity to the authenticated user's cart.</summary>
public sealed record AddCartItemCommand(Guid UserId, Guid ProductId, int Quantity) : IRequest<CartDto>;
