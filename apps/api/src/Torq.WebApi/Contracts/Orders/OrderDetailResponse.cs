namespace Torq.WebApi.Contracts.Orders;

/// <summary>HTTP response representation of full order details including the invoice download URL.</summary>
public sealed record OrderDetailResponse(
    Guid Id,
    string OrderNumber,
    string Status,
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount,
    string Currency,
    ShippingAddressResponse ShippingAddress,
    string PaymentReference,
    string InvoiceUrl,
    IReadOnlyList<OrderItemResponse> Items,
    DateTimeOffset CreatedAt);
