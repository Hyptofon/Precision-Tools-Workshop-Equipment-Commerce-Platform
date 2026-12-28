using MediatR;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Domain.Constants;

namespace Torq.Application.Features.Catalog.GetProductBySlug;

/// <summary>Serves a single active product by slug using Redis cache-aside.</summary>
public sealed class GetProductBySlugQueryHandler(
    ICatalogQueries queries,
    ICacheService cache)
    : IRequestHandler<GetProductBySlugQuery, CachedResponseDto<ProductDetailDto>>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

    public async Task<CachedResponseDto<ProductDetailDto>> Handle(
        GetProductBySlugQuery request,
        CancellationToken cancellationToken)
    {
        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        var cacheKey = TorqCacheKeys.ProductBySlug(normalizedSlug);

        var cached = await cache.GetAsync<ProductDetailDto>(cacheKey, cancellationToken);
        if (cached.Status == CacheLookupStatus.Hit && cached.Value is not null)
        {
            return new CachedResponseDto<ProductDetailDto>(cached.Value, CacheLookupStatus.Hit);
        }

        var product = await queries.GetProductBySlugAsync(normalizedSlug, cancellationToken)
            ?? throw ResourceNotFoundException.ProductBySlug(normalizedSlug);

        if (cached.Status == CacheLookupStatus.Bypass)
        {
            return new CachedResponseDto<ProductDetailDto>(product, CacheLookupStatus.Bypass);
        }

        await cache.SetAsync(cacheKey, product, CacheTtl, cancellationToken);
        return new CachedResponseDto<ProductDetailDto>(product, CacheLookupStatus.Miss);
    }
}
