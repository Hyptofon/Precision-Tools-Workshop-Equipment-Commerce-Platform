using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Domain.Constants;

namespace Torq.Application.Features.Catalog.ListBrands;

/// <summary>Serves brand facets via versioned Redis cache-aside.</summary>
public sealed class ListBrandsQueryHandler(
    ICatalogQueries queries,
    ICacheService cache)
    : IRequestHandler<ListBrandsQuery, CachedResponseDto<IReadOnlyList<CatalogFacetDto>>>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(15);

    public async Task<CachedResponseDto<IReadOnlyList<CatalogFacetDto>>> Handle(
        ListBrandsQuery request,
        CancellationToken cancellationToken)
    {
        var version = await cache.GetCatalogVersionAsync(cancellationToken);
        if (version == 0)
        {
            var uncached = await queries.ListBrandsAsync(cancellationToken);
            return new CachedResponseDto<IReadOnlyList<CatalogFacetDto>>(uncached, CacheLookupStatus.Bypass);
        }

        var cacheKey = $"{TorqCacheKeys.CatalogFacets(version)}:brands";
        var cached = await cache.GetAsync<IReadOnlyList<CatalogFacetDto>>(cacheKey, cancellationToken);
        if (cached.Status == CacheLookupStatus.Hit && cached.Value is not null)
        {
            return new CachedResponseDto<IReadOnlyList<CatalogFacetDto>>(cached.Value, CacheLookupStatus.Hit);
        }

        var items = await queries.ListBrandsAsync(cancellationToken);
        if (cached.Status == CacheLookupStatus.Bypass)
        {
            return new CachedResponseDto<IReadOnlyList<CatalogFacetDto>>(items, CacheLookupStatus.Bypass);
        }

        await cache.SetAsync(cacheKey, items, CacheTtl, cancellationToken);
        return new CachedResponseDto<IReadOnlyList<CatalogFacetDto>>(items, CacheLookupStatus.Miss);
    }
}
