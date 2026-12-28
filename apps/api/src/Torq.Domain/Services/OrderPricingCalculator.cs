using Torq.Domain.Exceptions;

namespace Torq.Domain.Services;

/// <summary>
/// Authoritative server-side pricing calculator (<see cref="VatRate"/> 20%,
/// free shipping at <see cref="FreeShippingThreshold"/>, otherwise <see cref="StandardShippingFee"/>,
/// currency <see cref="DefaultCurrency"/>, rounded with <see cref="MidpointRounding.AwayFromZero"/>).
/// </summary>
public static class OrderPricingCalculator
{
    public const decimal VatRate = 0.20m;
    public const decimal FreeShippingThreshold = 5000.00m;
    public const decimal StandardShippingFee = 150.00m;
    public const string DefaultCurrency = "UAH";

    /// <summary>
    /// Single authoritative money rounding helper used across all domain entities and order calculations.
    /// </summary>
    /// <param name="value">Monetary value to round to 2 decimal places.</param>
    /// <returns>Value rounded using <see cref="MidpointRounding.AwayFromZero"/>.</returns>
    public static decimal RoundMoney(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Computes subtotal, VAT, shipping, and total amounts for a collection of line items.</summary>
    /// <param name="items">Unit price and quantity pairs sourced strictly from server-side records.</param>
    /// <returns>Rounded <see cref="OrderPricingBreakdown"/> in <see cref="DefaultCurrency"/>.</returns>
    /// <exception cref="DomainRuleException">Any line item has non-positive unit price or quantity.</exception>
    public static OrderPricingBreakdown Calculate(IEnumerable<(decimal UnitPrice, int Quantity)> items)
    {
        var subtotal = 0m;
        foreach (var (unitPrice, quantity) in items)
        {
            if (unitPrice <= 0)
                throw new DomainRuleException("Unit price must be greater than zero.");
            if (quantity <= 0)
                throw new DomainRuleException("Quantity must be greater than zero.");

            subtotal += RoundMoney(unitPrice * quantity);
        }

        subtotal = RoundMoney(subtotal);
        var taxAmount = RoundMoney(subtotal * VatRate);
        // Empty cart (subtotal == 0) has no shipment, so shipping fee must stay 0 rather than StandardShippingFee.
        var shippingAmount = subtotal == 0m || subtotal >= FreeShippingThreshold
            ? 0.00m
            : StandardShippingFee;
        var totalAmount = RoundMoney(subtotal + taxAmount + shippingAmount);

        return new OrderPricingBreakdown(subtotal, taxAmount, shippingAmount, totalAmount);
    }
}
