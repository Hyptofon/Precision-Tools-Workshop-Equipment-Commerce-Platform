using MediatR;

namespace Torq.Application.Features.Cart.RemoveCartItem;

/// <summary>Removes a single line item from the user's cart.</summary>
public sealed record RemoveCartItemCommand(Guid UserId, Guid ItemId) : IRequest;
