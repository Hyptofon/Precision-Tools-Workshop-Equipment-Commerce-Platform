namespace Torq.Domain.Services;

/// <summary>
/// Authoritative server-side pricing calculator (VAT 20%, free shipping at 5000 UAH,
/// <see cref="MidpointRounding.AwayFromZero"/>).
/// </summary>
public static class OrderPricingCalculator
{
    public const decimal VatRate = 0.20m;
    public const decimal FreeShippingThreshold = 5000.00m;
    public const decimal StandardShippingFee = 150.00m;
    public const string DefaultCurrency = "UAH";

    public static decimal RoundMoney(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    public static OrderPricingBreakdown Calculate(IEnumerable<(decimal UnitPrice, int Quantity)> items)
    {
        var subtotal = 0m;
        foreach (var (unitPrice, quantity) in items)
        {
            if (unitPrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(items), "Unit price must be greater than zero.");
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(items), "Quantity must be greater than zero.");

            subtotal += RoundMoney(unitPrice * quantity);
        }

        subtotal = RoundMoney(subtotal);
        var taxAmount = RoundMoney(subtotal * VatRate);
        var shippingAmount = subtotal == 0m || subtotal >= FreeShippingThreshold
            ? 0.00m
            : StandardShippingFee;
        var totalAmount = RoundMoney(subtotal + taxAmount + shippingAmount);

        return new OrderPricingBreakdown(subtotal, taxAmount, shippingAmount, totalAmount);
    }
}
