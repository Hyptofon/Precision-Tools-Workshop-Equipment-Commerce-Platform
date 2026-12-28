using FluentAssertions;
using Torq.Application.Features.Catalog.ListProducts;
using Xunit;

namespace Torq.UnitTests.Application;

public sealed class ListProductsQueryValidatorTests
{
    private readonly ListProductsQueryValidator _validator = new();

    [Fact]
    public void Validate_DefaultQuery_Passes()
    {
        _validator.Validate(new ListProductsQuery()).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 12)]
    [InlineData(1, 0)]
    [InlineData(1, 49)]
    public void Validate_OutOfRangePagination_Fails(int page, int pageSize)
    {
        var query = new ListProductsQuery(Page: page, PageSize: pageSize);

        _validator.Validate(query).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_MinPriceGreaterThanMaxPrice_Fails()
    {
        var query = new ListProductsQuery(MinPrice: 500m, MaxPrice: 100m);

        _validator.Validate(query).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_InvalidSort_Fails()
    {
        var query = new ListProductsQuery(Sort: "drop_table");

        _validator.Validate(query).Errors.Should().Contain(e => e.PropertyName == nameof(ListProductsQuery.Sort));
    }
}
