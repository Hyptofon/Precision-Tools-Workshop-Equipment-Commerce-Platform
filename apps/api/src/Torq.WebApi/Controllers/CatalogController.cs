using MediatR;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Application.Features.Catalog.GetProductBySlug;
using Torq.Application.Features.Catalog.ListBrands;
using Torq.Application.Features.Catalog.ListCategories;
using Torq.Application.Features.Catalog.ListProducts;
using Torq.WebApi.Contracts.Catalog;
using Torq.WebApi.Extensions;

namespace Torq.WebApi.Controllers;

[ApiController]
[Route("api/v1")]
public sealed class CatalogController(IMediator mediator) : ControllerBase
{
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

    [HttpGet("categories")]
    [ProducesResponseType<IReadOnlyList<CatalogFacetDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CatalogFacetDto>>> ListCategories(
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCategoriesQuery(), cancellationToken);
        Response.SetCacheStatus(result.CacheStatus);
        return Ok(result.Data);
    }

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
