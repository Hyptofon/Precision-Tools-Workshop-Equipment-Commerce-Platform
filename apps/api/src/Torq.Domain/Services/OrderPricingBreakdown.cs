namespace Torq.Domain.Services;

/// <summary>Computed server-side monetary totals for a cart or order.</summary>
public sealed record OrderPricingBreakdown(
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount);
