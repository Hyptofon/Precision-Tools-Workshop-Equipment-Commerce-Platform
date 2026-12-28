namespace Torq.WebApi.Contracts.Catalog;

/// <summary>Query parameters for filtering, sorting, and paginating the public catalog.</summary>
/// <param name="Q">Case-insensitive search across product name, SKU, and short description.</param>
/// <param name="CategorySlug">One or more category slugs to filter by.</param>
/// <param name="BrandSlug">One or more brand slugs to filter by.</param>
/// <param name="MinPrice">Inclusive lower price bound (&gt;= 0).</param>
/// <param name="MaxPrice">Inclusive upper price bound (&gt;= <paramref name="MinPrice"/>).</param>
/// <param name="InStockOnly">When <c>true</c>, excludes products with zero stock.</param>
/// <param name="Sort">One of: <c>price_asc</c>, <c>price_desc</c>, <c>newest</c>, <c>name_asc</c>.</param>
/// <param name="Page">1-based page index (&gt;= 1).</param>
/// <param name="PageSize">Items per page (1–48).</param>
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
