namespace Torq.WebApi.Contracts.Catalog;

public sealed record ListProductsRequest(
    string? Q = null,
    string[]? CategorySlug = null,
    string[]? BrandSlug = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool InStockOnly = false,
    string? Sort = null,
    int Page = 1,
    int PageSize = 12);
