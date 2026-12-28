using Microsoft.EntityFrameworkCore;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Application.Features.Catalog.ListProducts;
using Torq.Infrastructure.Persistence;

namespace Torq.Infrastructure.Catalog;

/// <summary>Parameterized EF Core read queries for the public catalog (PostgreSQL <c>ILike</c> search).</summary>
public sealed class CatalogQueries(TorqDbContext db) : ICatalogQueries
{
    public async Task<PagedResultDto<ProductSummaryDto>> ListProductsAsync(
        ListProductsQuery query,
        CancellationToken cancellationToken = default)
    {
        var products = db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            products = products.Where(p =>
                EF.Functions.ILike(p.Name, pattern) ||
                EF.Functions.ILike(p.Sku, pattern) ||
                EF.Functions.ILike(p.ShortDescription, pattern));
        }

        if (query.CategorySlugs is { Length: > 0 })
        {
            var slugs = query.CategorySlugs.Select(s => s.Trim().ToLowerInvariant()).ToArray();
            products = products.Where(p => slugs.Contains(p.Category.Slug));
        }

        if (query.BrandSlugs is { Length: > 0 })
        {
            var slugs = query.BrandSlugs.Select(s => s.Trim().ToLowerInvariant()).ToArray();
            products = products.Where(p => slugs.Contains(p.Brand.Slug));
        }

        if (query.MinPrice.HasValue)
        {
            products = products.Where(p => p.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            products = products.Where(p => p.Price <= query.MaxPrice.Value);
        }

        if (query.InStockOnly)
        {
            products = products.Where(p => p.StockQuantity > 0);
        }

        products = (query.Sort?.Trim().ToLowerInvariant()) switch
        {
            "price_asc" => products.OrderBy(p => p.Price).ThenBy(p => p.Name),
            "price_desc" => products.OrderByDescending(p => p.Price).ThenBy(p => p.Name),
            "name_asc" => products.OrderBy(p => p.Name),
            _ => products.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Name)
        };

        var totalCount = await products.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var items = await products
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new ProductSummaryDto(
                p.Id,
                p.Sku,
                p.Slug,
                p.Name,
                p.ShortDescription,
                p.Price,
                p.StockQuantity,
                p.StockQuantity > 0,
                p.Category.Name,
                p.Category.Slug,
                p.Brand.Name,
                p.Brand.Slug,
                p.ImageUrl,
                p.ImageAlt))
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ProductSummaryDto>(items, query.Page, query.PageSize, totalCount, totalPages);
    }

    public async Task<ProductDetailDto?> GetProductBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return await db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Where(p => p.IsActive && p.Slug == slug)
            .Select(p => new ProductDetailDto(
                p.Id,
                p.Sku,
                p.Slug,
                p.Name,
                p.ShortDescription,
                p.Description,
                p.Price,
                p.StockQuantity,
                p.StockQuantity > 0,
                p.Category.Name,
                p.Category.Slug,
                p.Brand.Name,
                p.Brand.Slug,
                p.ImageUrl,
                p.ImageAlt,
                p.Version,
                p.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CatalogFacetDto>> ListCategoriesAsync(
        CancellationToken cancellationToken = default) =>
        await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CatalogFacetDto(c.Id, c.Name, c.Slug))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CatalogFacetDto>> ListBrandsAsync(
        CancellationToken cancellationToken = default) =>
        await db.Brands
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .Select(b => new CatalogFacetDto(b.Id, b.Name, b.Slug))
            .ToListAsync(cancellationToken);
}
