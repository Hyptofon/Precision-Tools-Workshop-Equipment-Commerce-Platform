namespace Torq.Application.Features.Catalog.Dtos;

public sealed record ProductSummaryDto(
    Guid Id,
    string Sku,
    string Slug,
    string Name,
    string ShortDescription,
    decimal Price,
    int StockQuantity,
    bool InStock,
    string CategoryName,
    string CategorySlug,
    string BrandName,
    string BrandSlug,
    string ImageUrl,
    string ImageAlt);
