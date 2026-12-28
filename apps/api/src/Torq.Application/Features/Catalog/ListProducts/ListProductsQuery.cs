using MediatR;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Catalog.ListProducts;

public sealed record ListProductsQuery(
    string? Search = null,
    string[]? CategorySlugs = null,
    string[]? BrandSlugs = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool InStockOnly = false,
    string? Sort = null,
    int Page = 1,
    int PageSize = 12) : IRequest<CachedResponseDto<PagedResultDto<ProductSummaryDto>>>;
