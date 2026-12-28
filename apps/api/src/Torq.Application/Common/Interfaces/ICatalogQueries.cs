using Torq.Application.Features.Catalog.Dtos;
using Torq.Application.Features.Catalog.ListProducts;

namespace Torq.Application.Common.Interfaces;

/// <summary>Read-only catalog query port backed by PostgreSQL.</summary>
public interface ICatalogQueries
{
    Task<PagedResultDto<ProductSummaryDto>> ListProductsAsync(
        ListProductsQuery query,
        CancellationToken cancellationToken = default);

    Task<ProductDetailDto?> GetProductBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CatalogFacetDto>> ListCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CatalogFacetDto>> ListBrandsAsync(CancellationToken cancellationToken = default);
}
