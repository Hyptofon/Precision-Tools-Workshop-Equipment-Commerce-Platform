using System.Security.Cryptography;
using System.Text;
using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Domain.Constants;

namespace Torq.Application.Features.Catalog.ListProducts;

/// <summary>Serves paginated catalog listings via Redis cache-aside keyed by catalog namespace version and normalized query hash.</summary>
public sealed class ListProductsQueryHandler(
    ICatalogQueries queries,
    ICacheService cache)
    : IRequestHandler<ListProductsQuery, CachedResponseDto<PagedResultDto<ProductSummaryDto>>>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    public async Task<CachedResponseDto<PagedResultDto<ProductSummaryDto>>> Handle(
        ListProductsQuery request,
        CancellationToken cancellationToken)
    {
        var version = await cache.GetCatalogVersionAsync(cancellationToken);
        if (version == 0)
        {
            var uncached = await queries.ListProductsAsync(request, cancellationToken);
            return new CachedResponseDto<PagedResultDto<ProductSummaryDto>>(uncached, CacheLookupStatus.Bypass);
        }

        var cacheKey = TorqCacheKeys.CatalogList(version, BuildQueryHash(request));
        var cached = await cache.GetAsync<PagedResultDto<ProductSummaryDto>>(cacheKey, cancellationToken);
        if (cached.Status == CacheLookupStatus.Hit && cached.Value is not null)
        {
            return new CachedResponseDto<PagedResultDto<ProductSummaryDto>>(cached.Value, CacheLookupStatus.Hit);
        }

        var data = await queries.ListProductsAsync(request, cancellationToken);
        if (cached.Status == CacheLookupStatus.Bypass)
        {
            return new CachedResponseDto<PagedResultDto<ProductSummaryDto>>(data, CacheLookupStatus.Bypass);
        }

        await cache.SetAsync(cacheKey, data, CacheTtl, cancellationToken);
        return new CachedResponseDto<PagedResultDto<ProductSummaryDto>>(data, CacheLookupStatus.Miss);
    }

    private static string BuildQueryHash(ListProductsQuery q)
    {
        var categories = string.Join(",", (q.CategorySlugs ?? []).Select(s => s.Trim().ToLowerInvariant()).Order());
        var brands = string.Join(",", (q.BrandSlugs ?? []).Select(s => s.Trim().ToLowerInvariant()).Order());
        var normalized =
            $"q={q.Search?.Trim().ToLowerInvariant()}|cat={categories}|brand={brands}|min={q.MinPrice}|max={q.MaxPrice}|stock={q.InStockOnly}|sort={q.Sort?.Trim().ToLowerInvariant()}|p={q.Page}|ps={q.PageSize}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexStringLower(bytes);
    }
}
