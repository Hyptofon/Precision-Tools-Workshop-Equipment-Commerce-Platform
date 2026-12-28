using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Orders.Dtos;

namespace Torq.Application.Features.Orders.Checkout;

/// <summary>Places an idempotent order from the user's cart inside a database transaction.</summary>
public sealed record CheckoutCommand(
    Guid UserId,
    string? IdempotencyKey,
    ShippingAddressDto ShippingAddress,
    string PaymentMethod) : IRequest<CheckoutExecutionResult>;
