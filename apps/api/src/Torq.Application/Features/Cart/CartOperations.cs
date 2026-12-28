using FluentValidation;
using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Cart.Dtos;

namespace Torq.Application.Features.Cart;

/// <summary>Retrieves the authenticated user's cart with server-side totals.</summary>
public sealed record GetCartQuery(Guid UserId) : IRequest<CartDto>;

public sealed class GetCartQueryHandler(ICartService cartService) : IRequestHandler<GetCartQuery, CartDto>
{
    public Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken) =>
        cartService.GetCartAsync(request.UserId, cancellationToken);
}

/// <summary>Adds a product quantity to the authenticated user's cart.</summary>
public sealed record AddCartItemCommand(Guid UserId, Guid ProductId, int Quantity) : IRequest<CartDto>;

public sealed class AddCartItemCommandValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Quantity).InclusiveBetween(1, 99);
    }
}

public sealed class AddCartItemCommandHandler(ICartService cartService) : IRequestHandler<AddCartItemCommand, CartDto>
{
    public Task<CartDto> Handle(AddCartItemCommand request, CancellationToken cancellationToken) =>
        cartService.AddItemAsync(request.UserId, request.ProductId, request.Quantity, cancellationToken);
}

/// <summary>Updates the quantity of an existing cart line item.</summary>
public sealed record UpdateCartItemCommand(Guid UserId, Guid ItemId, int Quantity) : IRequest<CartDto>;

public sealed class UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemCommandValidator()
    {
        RuleFor(x => x.ItemId).NotEmpty();
        RuleFor(x => x.Quantity).InclusiveBetween(1, 99);
    }
}

public sealed class UpdateCartItemCommandHandler(ICartService cartService) : IRequestHandler<UpdateCartItemCommand, CartDto>
{
    public Task<CartDto> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken) =>
        cartService.UpdateItemQuantityAsync(request.UserId, request.ItemId, request.Quantity, cancellationToken);
}

/// <summary>Removes a single line item from the user's cart.</summary>
public sealed record RemoveCartItemCommand(Guid UserId, Guid ItemId) : IRequest;

public sealed class RemoveCartItemCommandHandler(ICartService cartService) : IRequestHandler<RemoveCartItemCommand>
{
    public Task Handle(RemoveCartItemCommand request, CancellationToken cancellationToken) =>
        cartService.RemoveItemAsync(request.UserId, request.ItemId, cancellationToken);
}

/// <summary>Clears all items from the user's cart.</summary>
public sealed record ClearCartCommand(Guid UserId) : IRequest;

public sealed class ClearCartCommandHandler(ICartService cartService) : IRequestHandler<ClearCartCommand>
{
    public Task Handle(ClearCartCommand request, CancellationToken cancellationToken) =>
        cartService.ClearCartAsync(request.UserId, cancellationToken);
}
