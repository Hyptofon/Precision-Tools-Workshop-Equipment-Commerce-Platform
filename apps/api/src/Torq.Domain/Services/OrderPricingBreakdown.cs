namespace Torq.Domain.Services;

public sealed record OrderPricingBreakdown(
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount);
