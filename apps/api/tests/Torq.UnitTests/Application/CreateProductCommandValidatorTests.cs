using FluentAssertions;
using Torq.Application.Features.Admin.CreateProduct;
using Xunit;

namespace Torq.UnitTests.Application;

public sealed class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    private static CreateProductCommand CreateValid(string slug = "bosch-gbh-2-26", decimal price = 4999.99m, int stock = 5) =>
        new(
            Guid.NewGuid(),
            "trace-1",
            "BSH-001",
            slug,
            "Bosch GBH 2-26",
            "Rotary hammer",
            "Full description",
            price,
            stock,
            Guid.NewGuid(),
            Guid.NewGuid(),
            "/images/products/bosch.svg",
            "Bosch hammer");

    [Fact]
    public void Validate_ValidCommand_Passes()
    {
        _validator.Validate(CreateValid()).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("UpperCase")]
    [InlineData("has space")]
    [InlineData("bad--slug")]
    public void Validate_InvalidSlug_Fails(string slug)
    {
        _validator.Validate(CreateValid(slug: slug)).Errors
            .Should().Contain(e => e.PropertyName == nameof(CreateProductCommand.Slug));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(10, -1)]
    public void Validate_InvalidPriceOrStock_Fails(decimal price, int stock)
    {
        _validator.Validate(CreateValid(price: price, stock: stock)).IsValid.Should().BeFalse();
    }
}
