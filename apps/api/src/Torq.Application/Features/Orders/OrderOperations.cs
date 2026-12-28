using FluentValidation;
using MediatR;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Orders.Dtos;

namespace Torq.Application.Features.Orders;

/// <summary>Places an idempotent order from the user's cart inside a database transaction.</summary>
public sealed record CheckoutCommand(
    Guid UserId,
    string? IdempotencyKey,
    ShippingAddressDto ShippingAddress,
    string PaymentMethod) : IRequest<CheckoutExecutionResult>;

public sealed class CheckoutCommandValidator : AbstractValidator<CheckoutCommand>
{
    private static readonly string[] AllowedPaymentMethods = ["card", "bank_transfer", "cod"];

    public CheckoutCommandValidator()
    {
        RuleFor(x => x.ShippingAddress).NotNull();
        When(x => x.ShippingAddress is not null, () =>
        {
            RuleFor(x => x.ShippingAddress.RecipientName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.ShippingAddress.Phone).NotEmpty().MaximumLength(32);
            RuleFor(x => x.ShippingAddress.City).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ShippingAddress.StreetAddress).NotEmpty().MaximumLength(250);
            RuleFor(x => x.ShippingAddress.PostalCode).NotEmpty().MaximumLength(20);
        });
        RuleFor(x => x.PaymentMethod)
            .NotEmpty()
            .Must(m => AllowedPaymentMethods.Contains(m.Trim().ToLowerInvariant()))
            .WithMessage("paymentMethod must be one of: card, bank_transfer, cod.");
    }
}

public sealed class CheckoutCommandHandler(IOrderService orderService)
    : IRequestHandler<CheckoutCommand, CheckoutExecutionResult>
{
    public Task<CheckoutExecutionResult> Handle(CheckoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            throw UnprocessableEntityException.IdempotencyKeyMissing();
        }

        return orderService.CheckoutAsync(
            request.UserId,
            request.IdempotencyKey.Trim(),
            request.ShippingAddress,
            request.PaymentMethod.Trim().ToLowerInvariant(),
            cancellationToken);
    }
}

/// <summary>Lists orders belonging to the authenticated customer.</summary>
public sealed record ListOrdersQuery(Guid UserId) : IRequest<IReadOnlyList<OrderSummaryDto>>;

public sealed class ListOrdersQueryHandler(IOrderService orderService)
    : IRequestHandler<ListOrdersQuery, IReadOnlyList<OrderSummaryDto>>
{
    public Task<IReadOnlyList<OrderSummaryDto>> Handle(ListOrdersQuery request, CancellationToken cancellationToken) =>
        orderService.ListUserOrdersAsync(request.UserId, cancellationToken);
}

/// <summary>Returns order details enforcing ownership or admin role.</summary>
public sealed record GetOrderByIdQuery(Guid UserId, bool IsAdmin, Guid OrderId) : IRequest<OrderDetailDto>;

public sealed class GetOrderByIdQueryHandler(IOrderService orderService)
    : IRequestHandler<GetOrderByIdQuery, OrderDetailDto>
{
    public Task<OrderDetailDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken) =>
        orderService.GetOrderByIdAsync(request.UserId, request.IsAdmin, request.OrderId, cancellationToken);
}

/// <summary>Generates a PDF invoice for an order after enforcing ownership or admin role.</summary>
public sealed record GetOrderInvoiceQuery(Guid UserId, bool IsAdmin, Guid OrderId) : IRequest<(byte[] Content, string FileName)>;

public sealed class GetOrderInvoiceQueryHandler(IOrderService orderService)
    : IRequestHandler<GetOrderInvoiceQuery, (byte[] Content, string FileName)>
{
    public Task<(byte[] Content, string FileName)> Handle(GetOrderInvoiceQuery request, CancellationToken cancellationToken) =>
        orderService.GenerateInvoicePdfAsync(request.UserId, request.IsAdmin, request.OrderId, cancellationToken);
}
