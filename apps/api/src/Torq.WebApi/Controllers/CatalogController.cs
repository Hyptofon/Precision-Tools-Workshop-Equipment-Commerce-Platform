using MediatR;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Application.Features.Catalog.GetProductBySlug;
using Torq.Application.Features.Catalog.ListBrands;
using Torq.Application.Features.Catalog.ListCategories;
using Torq.Application.Features.Catalog.ListProducts;
using Torq.WebApi.Contracts.Catalog;
using Torq.WebApi.Extensions;

namespace Torq.WebApi.Controllers;

/// <summary>
/// Public catalog endpoints backed by PostgreSQL with Redis Cache-Aside namespace versioning.
/// Responses include the <c>X-Cache</c> header (<c>MISS</c>, <c>HIT</c>, or <c>BYPASS</c>).
/// </summary>
[ApiController]
[Route("api/v1")]
public sealed class CatalogController(IMediator mediator) : ControllerBase
{
    /// <summary>Searches, filters, sorts, and paginates active products.</summary>
    /// <param name="request">Query parameters including search, category/brand slugs, price bounds, sort, and pagination.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Paginated list of matching active products.</returns>
    /// <remarks>Results are cached per normalized query hash under <c>torq:catalog:v{ver}:list:*</c>.</remarks>
    /// <exception cref="FluentValidation.ValidationException">Invalid filter, sort value, or pagination bounds.</exception>
    /// <response code="200">Paginated list of active products.</response>
    /// <response code="400">Invalid filter, sort value, or pagination bounds.</response>
    [HttpGet("products")]
    [ProducesResponseType<PagedResultDto<ProductSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<ProductSummaryDto>>> ListProducts(
        [FromQuery] ListProductsRequest request,
        CancellationToken cancellationToken)
    {
        var query = new ListProductsQuery(
            request.Q,
            request.CategorySlug,
            request.BrandSlug,
            request.MinPrice,
            request.MaxPrice,
            request.InStockOnly,
            request.Sort,
            request.Page,
            request.PageSize);

        var result = await mediator.Send(query, cancellationToken);
        Response.SetCacheStatus(result.CacheStatus);
        return Ok(result.Data);
    }

    /// <summary>Returns full details for a single active product by its URL slug.</summary>
    /// <param name="slug">Unique product URL slug (for example, <c>bosch-gsr-18v-50</c>).</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Full product details including stock status and concurrency version.</returns>
    /// <exception cref="ResourceNotFoundException">No active product matches <paramref name="slug"/>.</exception>
    /// <response code="200">Product details.</response>
    /// <response code="404">Active product with the specified slug was not found.</response>
    [HttpGet("products/{slug}")]
    [ProducesResponseType<ProductDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailDto>> GetProductBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductBySlugQuery(slug), cancellationToken);
        Response.SetCacheStatus(result.CacheStatus);
        return Ok(result.Data);
    }

    /// <summary>Lists all product categories ordered alphabetically.</summary>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Alphabetically sorted category facets.</returns>
    /// <response code="200">List of categories.</response>
    [HttpGet("categories")]
    [ProducesResponseType<IReadOnlyList<CatalogFacetDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CatalogFacetDto>>> ListCategories(
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCategoriesQuery(), cancellationToken);
        Response.SetCacheStatus(result.CacheStatus);
        return Ok(result.Data);
    }

    /// <summary>Lists all product brands ordered alphabetically.</summary>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Alphabetically sorted brand facets.</returns>
    /// <response code="200">List of brands.</response>
    [HttpGet("brands")]
    [ProducesResponseType<IReadOnlyList<CatalogFacetDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CatalogFacetDto>>> ListBrands(
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBrandsQuery(), cancellationToken);
        Response.SetCacheStatus(result.CacheStatus);
        return Ok(result.Data);
    }
}
