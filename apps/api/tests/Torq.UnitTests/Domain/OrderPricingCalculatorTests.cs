using FluentAssertions;
using Torq.Domain.Exceptions;
using Torq.Domain.Services;
using Xunit;

namespace Torq.UnitTests.Domain;

public sealed class OrderPricingCalculatorTests
{
    [Fact]
    public void Calculate_EmptyItems_ReturnsZeroTotalsWithoutShipping()
    {
        var result = OrderPricingCalculator.Calculate([]);

        result.Subtotal.Should().Be(0.00m);
        result.TaxAmount.Should().Be(0.00m);
        result.ShippingAmount.Should().Be(0.00m);
        result.TotalAmount.Should().Be(0.00m);
    }

    [Fact]
    public void Calculate_BelowFreeShippingThreshold_AppliesStandardShippingAndVat()
    {
        var result = OrderPricingCalculator.Calculate([(1000.00m, 2)]);

        result.Subtotal.Should().Be(2000.00m);
        result.TaxAmount.Should().Be(400.00m);
        result.ShippingAmount.Should().Be(OrderPricingCalculator.StandardShippingFee);
        result.TotalAmount.Should().Be(2550.00m);
    }

    [Fact]
    public void Calculate_AtExactFreeShippingThreshold_WaivesShippingFee()
    {
        var result = OrderPricingCalculator.Calculate([(OrderPricingCalculator.FreeShippingThreshold, 1)]);

        result.Subtotal.Should().Be(5000.00m);
        result.TaxAmount.Should().Be(1000.00m);
        result.ShippingAmount.Should().Be(0.00m);
        result.TotalAmount.Should().Be(6000.00m);
    }

    [Fact]
    public void RoundMoney_UsesAwayFromZeroMidpointRounding()
    {
        OrderPricingCalculator.RoundMoney(10.005m).Should().Be(10.01m);
        OrderPricingCalculator.RoundMoney(10.015m).Should().Be(10.02m);
    }

    [Fact]
    public void Calculate_LineItemsWithFractionalPrices_RoundsPerLineAndTotal()
    {
        var result = OrderPricingCalculator.Calculate([(10.005m, 1), (10.015m, 1)]);

        result.Subtotal.Should().Be(20.03m);
        result.TaxAmount.Should().Be(4.01m);
        result.ShippingAmount.Should().Be(150.00m);
        result.TotalAmount.Should().Be(174.04m);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(100, 0)]
    [InlineData(100, -2)]
    public void Calculate_InvalidPriceOrQuantity_ThrowsDomainRuleException(decimal price, int quantity)
    {
        var act = () => OrderPricingCalculator.Calculate([(price, quantity)]);

        act.Should().Throw<DomainRuleException>();
    }
}
