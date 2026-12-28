using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Cart.Dtos;

namespace Torq.Application.Features.Cart.AddCartItem;

public sealed class AddCartItemCommandHandler(ICartService cartService) : IRequestHandler<AddCartItemCommand, CartDto>
{
    public Task<CartDto> Handle(AddCartItemCommand request, CancellationToken cancellationToken) =>
        cartService.AddItemAsync(request.UserId, request.ProductId, request.Quantity, cancellationToken);
}
