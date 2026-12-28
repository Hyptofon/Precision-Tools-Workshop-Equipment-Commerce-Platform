namespace Torq.Application.Features.Orders.Dtos;

/// <summary>Full order detail including totals, immutable items, and address snapshot.</summary>
public sealed record OrderDetailDto(
    Guid Id,
    string OrderNumber,
    string Status,
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount,
    string Currency,
    ShippingAddressDto ShippingAddress,
    string PaymentReference,
    IReadOnlyList<OrderItemDto> Items,
    DateTimeOffset CreatedAt);
