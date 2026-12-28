using MediatR;
using Torq.Application.Common.Interfaces;

namespace Torq.Application.Features.Cart.RemoveCartItem;

public sealed class RemoveCartItemCommandHandler(ICartService cartService) : IRequestHandler<RemoveCartItemCommand>
{
    public Task Handle(RemoveCartItemCommand request, CancellationToken cancellationToken) =>
        cartService.RemoveItemAsync(request.UserId, request.ItemId, cancellationToken);
}
