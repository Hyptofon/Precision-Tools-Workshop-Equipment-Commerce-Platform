using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Cart.Dtos;

namespace Torq.Application.Features.Cart.GetCart;

public sealed class GetCartQueryHandler(ICartService cartService) : IRequestHandler<GetCartQuery, CartDto>
{
    public Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken) =>
        cartService.GetCartAsync(request.UserId, cancellationToken);
}
