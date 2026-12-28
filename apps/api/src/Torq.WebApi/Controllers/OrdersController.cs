using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Features.Orders.Checkout;
using Torq.Application.Features.Orders.GetOrderById;
using Torq.Application.Features.Orders.GetOrderInvoice;
using Torq.Application.Features.Orders.ListOrders;
using Torq.WebApi.Auth;
using Torq.WebApi.Contracts.Orders;

namespace Torq.WebApi.Controllers;

/// <summary>Authenticated checkout, order history, and ownership-guarded PDF invoice endpoints.</summary>
[ApiController]
[Authorize]
[Route("api/v1/orders")]
public sealed class OrdersController(IMediator mediator) : ControllerBase
{
    /// <summary>Creates an order from the current cart using transactional stock deduction and idempotency.</summary>
    /// <param name="request">Shipping address snapshot and payment method.</param>
    /// <param name="idempotencyKey">Required unique key preventing duplicate orders on retries.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Created (or replayed) order details including the invoice download URL.</returns>
    /// <remarks>
    /// Replaying the same <c>Idempotency-Key</c> with an identical payload returns the saved order without double-deducting stock.
    /// Replaying it with a different payload returns <c>422 IDEMPOTENCY_PAYLOAD_MISMATCH</c>.
    /// </remarks>
    /// <response code="201">Order placed (or replayed from idempotency record).</response>
    /// <response code="400">Empty cart or validation failure.</response>
    /// <response code="409">Insufficient stock during atomic checkout (<c>INSUFFICIENT_STOCK</c>).</response>
    /// <response code="422">Missing or mismatched <c>Idempotency-Key</c>.</response>
    /// <response code="502">Payment gateway failure; transaction rolled back and cart preserved.</response>
    [HttpPost]
    [ProducesResponseType<OrderDetailResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<OrderDetailResponse>> Checkout(
        [FromBody] CheckoutRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CheckoutCommand(User.GetRequiredUserId(), idempotencyKey, request.ShippingAddress.ToDto(), request.PaymentMethod),
            cancellationToken);

        Response.Headers["X-Idempotent-Replay"] = result.Replayed ? "true" : "false";
        return StatusCode(result.StatusCode, result.Order.ToResponse());
    }

    /// <summary>Lists all orders placed by the authenticated user.</summary>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Orders ordered newest-first.</returns>
    /// <response code="200">User order history.</response>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<OrderSummaryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderSummaryResponse>>> ListOrders(CancellationToken cancellationToken)
    {
        var orders = await mediator.Send(new ListOrdersQuery(User.GetRequiredUserId()), cancellationToken);
        return Ok(orders.Select(o => o.ToResponse()).ToList());
    }

    /// <summary>Returns full details for a single order (owner or admin only).</summary>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Order details and immutable item snapshots.</returns>
    /// <response code="200">Order details.</response>
    /// <response code="403">Caller does not own this order and is not an admin.</response>
    /// <response code="404">Order not found.</response>
    [HttpGet("{orderId:guid}")]
    [ProducesResponseType<OrderDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetailResponse>> GetOrder(Guid orderId, CancellationToken cancellationToken) =>
        Ok((await mediator.Send(new GetOrderByIdQuery(User.GetRequiredUserId(), User.IsAdmin(), orderId), cancellationToken)).ToResponse());

    /// <summary>Downloads the generated PDF invoice for an order (owner or admin only).</summary>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>PDF binary stream (<c>application/pdf</c>).</returns>
    /// <response code="200">PDF invoice file.</response>
    /// <response code="403">Caller does not own this order and is not an admin.</response>
    /// <response code="404">Order not found.</response>
    [HttpGet("{orderId:guid}/invoice")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadInvoice(Guid orderId, CancellationToken cancellationToken)
    {
        var (content, fileName) = await mediator.Send(
            new GetOrderInvoiceQuery(User.GetRequiredUserId(), User.IsAdmin(), orderId),
            cancellationToken);

        return File(content, "application/pdf", fileName);
    }
}
