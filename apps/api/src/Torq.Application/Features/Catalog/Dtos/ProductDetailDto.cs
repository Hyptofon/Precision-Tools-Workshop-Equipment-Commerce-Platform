namespace Torq.Application.Features.Catalog.Dtos;

public sealed record ProductDetailDto(
    Guid Id,
    string Sku,
    string Slug,
    string Name,
    string ShortDescription,
    string Description,
    decimal Price,
    int StockQuantity,
    bool InStock,
    string CategoryName,
    string CategorySlug,
    string BrandName,
    string BrandSlug,
    string ImageUrl,
    string ImageAlt,
    long Version,
    DateTimeOffset UpdatedAt);
