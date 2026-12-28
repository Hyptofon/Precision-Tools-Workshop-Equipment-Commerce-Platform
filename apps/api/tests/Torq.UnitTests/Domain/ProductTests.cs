using FluentAssertions;
using Torq.Domain.Entities;
using Torq.Domain.Exceptions;
using Xunit;

namespace Torq.UnitTests.Domain;

public sealed class ProductTests
{
    private static Product CreateSample(decimal price = 100.005m, int stock = 5) =>
        Product.Create(
            sku: " trq-001 ",
            slug: " Makita-Drill ",
            name: "  Cordless Drill  ",
            shortDescription: "Short",
            description: "Full",
            price: price,
            stockQuantity: stock,
            categoryId: Guid.NewGuid(),
            brandId: Guid.NewGuid(),
            imageUrl: "/images/products/drill.svg",
            imageAlt: "Cordless drill");

    [Fact]
    public void Create_NormalizesIdentifiersAndRoundsPrice()
    {
        var product = CreateSample();

        product.Sku.Should().Be("TRQ-001");
        product.Slug.Should().Be("makita-drill");
        product.Name.Should().Be("Cordless Drill");
        product.Price.Should().Be(100.01m);
        product.IsActive.Should().BeTrue();
        product.Version.Should().Be(1);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-10, 1)]
    [InlineData(10, -1)]
    public void Create_InvalidPriceOrStock_ThrowsDomainRuleException(decimal price, int stock)
    {
        var act = () => CreateSample(price, stock);

        act.Should().Throw<DomainRuleException>();
    }

    [Fact]
    public void DeductStock_SufficientStock_DecrementsAndBumpsVersion()
    {
        var product = CreateSample(stock: 3);

        product.DeductStock(2);

        product.StockQuantity.Should().Be(1);
        product.Version.Should().Be(2);
    }

    [Fact]
    public void DeductStock_InsufficientStock_ThrowsInsufficientStockException()
    {
        var product = CreateSample(stock: 1);

        var act = () => product.DeductStock(2);

        act.Should().Throw<InsufficientStockException>();
        product.StockQuantity.Should().Be(1);
    }

    [Fact]
    public void RestoreStock_PositiveQuantity_IncrementsAndBumpsVersion()
    {
        var product = CreateSample(stock: 1);

        product.RestoreStock(4);

        product.StockQuantity.Should().Be(5);
        product.Version.Should().Be(2);
    }

    [Fact]
    public void Deactivate_MarksProductInactiveAndBumpsVersion()
    {
        var product = CreateSample();

        product.Deactivate();

        product.IsActive.Should().BeFalse();
        product.Version.Should().Be(2);
    }
}
