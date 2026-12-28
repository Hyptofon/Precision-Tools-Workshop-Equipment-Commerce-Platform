using MediatR;
using Torq.Application.Common.Interfaces;

namespace Torq.Application.Features.Cart.ClearCart;

public sealed class ClearCartCommandHandler(ICartService cartService) : IRequestHandler<ClearCartCommand>
{
    public Task Handle(ClearCartCommand request, CancellationToken cancellationToken) =>
        cartService.ClearCartAsync(request.UserId, cancellationToken);
}
