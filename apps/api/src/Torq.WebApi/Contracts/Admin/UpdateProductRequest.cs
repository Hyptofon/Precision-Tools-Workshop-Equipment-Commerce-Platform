namespace Torq.WebApi.Contracts.Admin;

/// <summary>Request payload to update an existing catalog product with optimistic concurrency.</summary>
/// <param name="ExpectedVersion">Last-read product <c>version</c>; mismatches return <c>409 CONCURRENCY_CONFLICT</c>.</param>
/// <param name="Name">Display title (max 200 chars).</param>
/// <param name="ShortDescription">Brief catalog card summary (max 500 chars).</param>
/// <param name="Description">Full product specification text.</param>
/// <param name="Price">Unit price in UAH; must be greater than zero.</param>
/// <param name="StockQuantity">Updated stock count; must be non-negative.</param>
/// <param name="CategoryId">Existing category identifier.</param>
/// <param name="BrandId">Existing brand identifier.</param>
/// <param name="ImageUrl">Product image URL (max 500 chars).</param>
/// <param name="ImageAlt">Accessible image alternative text (max 255 chars).</param>
/// <param name="IsActive">Whether the product is visible in the public catalog.</param>
public sealed record UpdateProductRequest(
    long ExpectedVersion,
    string Name,
    string ShortDescription,
    string Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    Guid BrandId,
    string ImageUrl,
    string ImageAlt,
    bool IsActive);
