namespace Torq.WebApi.Contracts.Admin;

/// <summary>Request payload to create a new catalog product.</summary>
/// <param name="Sku">Unique stock keeping unit code (normalized to uppercase, max 64 chars).</param>
/// <param name="Slug">Unique lowercase URL slug matching <c>^[a-z0-9]+(?:-[a-z0-9]+)*$</c>.</param>
/// <param name="Name">Display title (max 200 chars).</param>
/// <param name="ShortDescription">Brief catalog card summary (max 500 chars).</param>
/// <param name="Description">Full product specification text.</param>
/// <param name="Price">Unit price in UAH; must be greater than zero.</param>
/// <param name="StockQuantity">Initial stock count; must be non-negative.</param>
/// <param name="CategoryId">Existing category identifier.</param>
/// <param name="BrandId">Existing brand identifier.</param>
/// <param name="ImageUrl">Product image URL (max 500 chars).</param>
/// <param name="ImageAlt">Accessible image alternative text (max 255 chars).</param>
public sealed record CreateProductRequest(
    string Sku,
    string Slug,
    string Name,
    string ShortDescription,
    string Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    Guid BrandId,
    string ImageUrl,
    string ImageAlt);
