using System.Diagnostics;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Features.Admin.CreateProduct;
using Torq.Application.Features.Admin.DeactivateProduct;
using Torq.Application.Features.Admin.ListAdminOrders;
using Torq.Application.Features.Admin.ListAuditLogs;
using Torq.Application.Features.Admin.UpdateOrderStatus;
using Torq.Application.Features.Admin.UpdateProduct;
using Torq.Application.Features.Catalog.Dtos;
using Torq.WebApi.Auth;
using Torq.WebApi.Contracts.Admin;

namespace Torq.WebApi.Controllers;

/// <summary>Privileged backoffice endpoints for catalog management, order lifecycle transitions, and audit logs.</summary>
[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin")]
public sealed class AdminController(IMediator mediator) : ControllerBase
{
    /// <summary>Creates a new active catalog product and invalidates Redis catalog caches.</summary>
    /// <param name="request">Product details including unique SKU/slug, price, stock, category, and brand.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>The created product details including initial <c>version = 1</c>.</returns>
    /// <remarks>Records a <c>product.created</c> audit event and increments <c>torq:catalog:version</c> post-commit.</remarks>
    /// <response code="201">Product created.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Admin role required.</response>
    /// <response code="404">Referenced category or brand does not exist.</response>
    /// <response code="409">A product with the same SKU or slug already exists.</response>
    [HttpPost("products")]
    [ProducesResponseType<ProductDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDetailDto>> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        var created = await mediator.Send(
            new CreateProductCommand(
                User.GetRequiredUserId(),
                traceId,
                request.Sku,
                request.Slug,
                request.Name,
                request.ShortDescription,
                request.Description,
                request.Price,
                request.StockQuantity,
                request.CategoryId,
                request.BrandId,
                request.ImageUrl,
                request.ImageAlt),
            cancellationToken);

        return CreatedAtAction(
            actionName: nameof(CatalogController.GetProductBySlug),
            controllerName: "Catalog",
            routeValues: new { slug = created.Slug },
            value: created);
    }

    /// <summary>Updates an existing product guarded by optimistic concurrency (<c>expectedVersion</c>).</summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="request">Updated attributes and the last-read <c>expectedVersion</c>.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>The updated product details with incremented <c>version</c>.</returns>
    /// <remarks>Records a <c>product.updated</c> audit diff and invalidates both the catalog namespace and product slug cache key.</remarks>
    /// <response code="200">Product updated.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Admin role required.</response>
    /// <response code="404">Product, category, or brand not found.</response>
    /// <response code="409">Optimistic concurrency mismatch (<c>CONCURRENCY_CONFLICT</c>).</response>
    [HttpPut("products/{id:guid}")]
    [ProducesResponseType<ProductDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDetailDto>> UpdateProduct(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        var updated = await mediator.Send(
            new UpdateProductCommand(
                User.GetRequiredUserId(),
                traceId,
                id,
                request.ExpectedVersion,
                request.Name,
                request.ShortDescription,
                request.Description,
                request.Price,
                request.StockQuantity,
                request.CategoryId,
                request.BrandId,
                request.ImageUrl,
                request.ImageAlt,
                request.IsActive),
            cancellationToken);

        return Ok(updated);
    }

    /// <summary>Soft-deactivates a product so it is excluded from the public catalog.</summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>No content on success.</returns>
    /// <remarks>Records a <c>product.deactivated</c> audit event and invalidates Redis catalog caches post-commit.</remarks>
    /// <response code="204">Product deactivated.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Admin role required.</response>
    /// <response code="404">Product not found.</response>
    [HttpDelete("products/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateProduct(Guid id, CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        await mediator.Send(new DeactivateProductCommand(User.GetRequiredUserId(), traceId, id), cancellationToken);
        return NoContent();
    }

    /// <summary>Lists all orders across all customers with optional status filtering and pagination.</summary>
    /// <param name="status">Optional filter (<c>paid</c>, <c>processing</c>, <c>shipped</c>, <c>delivered</c>, <c>cancelled</c>).</param>
    /// <param name="page">1-based page number.</param>
    /// <param name="pageSize">Items per page (1..48).</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Paginated list of order summaries ordered newest-first.</returns>
    /// <response code="200">Paginated order list.</response>
    /// <response code="400">Invalid status or pagination arguments.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Admin role required.</response>
    [HttpGet("orders")]
    [ProducesResponseType<PagedResultDto<AdminOrderSummaryResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResultDto<AdminOrderSummaryResponse>>> ListOrders(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new ListAdminOrdersQuery(status, page, pageSize), cancellationToken);
        var mapped = new PagedResultDto<AdminOrderSummaryResponse>(
            result.Items.Select(o => o.ToResponse()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount,
            result.TotalPages);
        return Ok(mapped);
    }

    /// <summary>Transitions an order status using <see cref="Torq.Domain.Services.OrderStateMachine"/>.</summary>
    /// <param name="id">Order identifier.</param>
    /// <param name="request">Target order lifecycle status.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>The updated order summary.</returns>
    /// <remarks>
    /// Transitioning to <c>cancelled</c> atomically restores product stock in PostgreSQL and invalidates Redis catalog caches.
    /// Transitioning to <c>shipped</c> or <c>cancelled</c> queues an <c>OrderStatusUpdated</c> outbox email.
    /// </remarks>
    /// <response code="200">Order status updated.</response>
    /// <response code="400">Invalid status value or disallowed state transition.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Admin role required.</response>
    /// <response code="404">Order not found.</response>
    [HttpPatch("orders/{id:guid}/status")]
    [ProducesResponseType<AdminOrderSummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdminOrderSummaryResponse>> UpdateOrderStatus(
        Guid id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        var updated = await mediator.Send(
            new UpdateOrderStatusCommand(User.GetRequiredUserId(), traceId, id, request.Status),
            cancellationToken);
        return Ok(updated.ToResponse());
    }

    /// <summary>Returns a paginated, newest-first view of immutable administrative audit events.</summary>
    /// <param name="page">1-based page number.</param>
    /// <param name="pageSize">Items per page (1..48).</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Paginated list of audit trail entries.</returns>
    /// <response code="200">Paginated audit log entries.</response>
    /// <response code="400">Invalid pagination arguments.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Admin role required.</response>
    [HttpGet("audit-logs")]
    [ProducesResponseType<PagedResultDto<AuditEventResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResultDto<AuditEventResponse>>> ListAuditLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new ListAuditLogsQuery(page, pageSize), cancellationToken);
        var mapped = new PagedResultDto<AuditEventResponse>(
            result.Items.Select(a => a.ToResponse()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount,
            result.TotalPages);
        return Ok(mapped);
    }
}
