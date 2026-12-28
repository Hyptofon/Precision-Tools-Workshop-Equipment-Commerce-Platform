using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Features.Cart.AddCartItem;
using Torq.Application.Features.Cart.ClearCart;
using Torq.Application.Features.Cart.GetCart;
using Torq.Application.Features.Cart.RemoveCartItem;
using Torq.Application.Features.Cart.UpdateCartItem;
using Torq.WebApi.Auth;
using Torq.WebApi.Contracts.Cart;

namespace Torq.WebApi.Controllers;

/// <summary>Authenticated server-side shopping cart endpoints with authoritative server-side pricing.</summary>
[ApiController]
[Authorize]
[Route("api/v1/cart")]
public sealed class CartController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns the current user's cart and server-calculated totals.</summary>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>The user's cart snapshot.</returns>
    /// <response code="200">Current cart contents and totals.</response>
    /// <response code="401">Authentication required.</response>
    [HttpGet]
    [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CartResponse>> GetCart(CancellationToken cancellationToken) =>
        Ok((await mediator.Send(new GetCartQuery(User.GetRequiredUserId()), cancellationToken)).ToResponse());

    /// <summary>Adds a product quantity to the current user's cart.</summary>
    /// <param name="request">Product identifier and quantity to add.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Updated cart snapshot.</returns>
    /// <response code="200">Item added.</response>
    /// <response code="404">Active product not found.</response>
    /// <response code="409">Requested quantity exceeds available stock (<c>INSUFFICIENT_STOCK</c>).</response>
    [HttpPost("items")]
    [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CartResponse>> AddItem(
        [FromBody] AddCartItemRequest request,
        CancellationToken cancellationToken) =>
        Ok((await mediator.Send(
            new AddCartItemCommand(User.GetRequiredUserId(), request.ProductId, request.Quantity),
            cancellationToken)).ToResponse());

    /// <summary>Updates the quantity of an existing cart line item.</summary>
    /// <param name="itemId">Cart item identifier.</param>
    /// <param name="request">Updated quantity.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Updated cart snapshot.</returns>
    /// <response code="200">Item quantity updated.</response>
    /// <response code="404">Cart item not found.</response>
    /// <response code="409">Insufficient stock for the requested quantity.</response>
    [HttpPatch("items/{itemId:guid}")]
    [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CartResponse>> UpdateItem(
        Guid itemId,
        [FromBody] UpdateCartItemRequest request,
        CancellationToken cancellationToken) =>
        Ok((await mediator.Send(
            new UpdateCartItemCommand(User.GetRequiredUserId(), itemId, request.Quantity),
            cancellationToken)).ToResponse());

    /// <summary>Removes a single item from the current user's cart.</summary>
    /// <param name="itemId">Cart item identifier.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Empty <c>204 No Content</c> response.</returns>
    /// <response code="204">Item removed.</response>
    /// <response code="404">Cart item not found.</response>
    [HttpDelete("items/{itemId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveItem(Guid itemId, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveCartItemCommand(User.GetRequiredUserId(), itemId), cancellationToken);
        return NoContent();
    }

    /// <summary>Clears all items from the current user's cart.</summary>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Empty <c>204 No Content</c> response.</returns>
    /// <response code="204">Cart cleared.</response>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ClearCart(CancellationToken cancellationToken)
    {
        await mediator.Send(new ClearCartCommand(User.GetRequiredUserId()), cancellationToken);
        return NoContent();
    }
}
