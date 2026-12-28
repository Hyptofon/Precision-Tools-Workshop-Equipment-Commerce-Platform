using MediatR;

namespace Torq.Application.Features.Cart.ClearCart;

/// <summary>Clears all items from the user's cart.</summary>
public sealed record ClearCartCommand(Guid UserId) : IRequest;
