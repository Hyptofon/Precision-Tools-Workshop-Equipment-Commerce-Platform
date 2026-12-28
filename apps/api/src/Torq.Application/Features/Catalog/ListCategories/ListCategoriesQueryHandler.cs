using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Domain.Constants;

namespace Torq.Application.Features.Catalog.ListCategories;

/// <summary>Serves category facets via versioned Redis cache-aside.</summary>
public sealed class ListCategoriesQueryHandler(
    ICatalogQueries queries,
    ICacheService cache)
    : IRequestHandler<ListCategoriesQuery, CachedResponseDto<IReadOnlyList<CatalogFacetDto>>>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(15);

    public async Task<CachedResponseDto<IReadOnlyList<CatalogFacetDto>>> Handle(
        ListCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var version = await cache.GetCatalogVersionAsync(cancellationToken);
        if (version == 0)
        {
            var uncached = await queries.ListCategoriesAsync(cancellationToken);
            return new CachedResponseDto<IReadOnlyList<CatalogFacetDto>>(uncached, CacheLookupStatus.Bypass);
        }

        var cacheKey = $"{TorqCacheKeys.CatalogFacets(version)}:categories";
        var cached = await cache.GetAsync<IReadOnlyList<CatalogFacetDto>>(cacheKey, cancellationToken);
        if (cached.Status == CacheLookupStatus.Hit && cached.Value is not null)
        {
            return new CachedResponseDto<IReadOnlyList<CatalogFacetDto>>(cached.Value, CacheLookupStatus.Hit);
        }

        var items = await queries.ListCategoriesAsync(cancellationToken);
        if (cached.Status == CacheLookupStatus.Bypass)
        {
            return new CachedResponseDto<IReadOnlyList<CatalogFacetDto>>(items, CacheLookupStatus.Bypass);
        }

        await cache.SetAsync(cacheKey, items, CacheTtl, cancellationToken);
        return new CachedResponseDto<IReadOnlyList<CatalogFacetDto>>(items, CacheLookupStatus.Miss);
    }
}
