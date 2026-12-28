using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Cart.Dtos;

namespace Torq.Application.Features.Cart.UpdateCartItem;

public sealed class UpdateCartItemCommandHandler(ICartService cartService) : IRequestHandler<UpdateCartItemCommand, CartDto>
{
    public Task<CartDto> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken) =>
        cartService.UpdateItemQuantityAsync(request.UserId, request.ItemId, request.Quantity, cancellationToken);
}
