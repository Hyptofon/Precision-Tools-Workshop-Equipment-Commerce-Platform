namespace Torq.Application.Features.Orders.Dtos;

/// <summary>Shipping address captured as an immutable snapshot on checkout.</summary>
public sealed record ShippingAddressDto(
    string RecipientName,
    string Phone,
    string City,
    string StreetAddress,
    string PostalCode);

/// <summary>Summary projection for customer order history lists.</summary>
public sealed record OrderSummaryDto(
    Guid Id,
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    string Currency,
    int ItemCount,
    DateTimeOffset CreatedAt);

/// <summary>Immutable line item snapshot recorded at checkout time.</summary>
public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductSku,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

/// <summary>Full order detail including totals, items, address snapshot, and invoice link.</summary>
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
    string InvoiceUrl,
    IReadOnlyList<OrderItemDto> Items,
    DateTimeOffset CreatedAt);
