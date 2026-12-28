using Torq.Application.Features.Orders.Dtos;

namespace Torq.WebApi.Contracts.Orders;

/// <summary>Checkout request payload. Prices, discounts, and totals are always calculated on the server.</summary>
/// <param name="ShippingAddress">Destination address snapshot for the order.</param>
/// <param name="PaymentMethod">Payment method: <c>card</c>, <c>bank_transfer</c>, or <c>cod</c>.</param>
public sealed record CheckoutRequest(ShippingAddressDto ShippingAddress, string PaymentMethod);
