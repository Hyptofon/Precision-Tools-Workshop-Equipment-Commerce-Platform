using Torq.Application.Features.Cart.Dtos;

namespace Torq.WebApi.Contracts.Cart;

internal static class CartMappings
{
    public static CartResponse ToResponse(this CartDto dto) =>
        new(
            dto.Items.Select(i => new CartItemResponse(
                i.Id,
                i.ProductId,
                i.Sku,
                i.Slug,
                i.ProductName,
                i.UnitPrice,
                i.Quantity,
                i.AvailableStock,
                i.LineTotal,
                i.ImageUrl,
                i.ImageAlt)).ToList(),
            dto.Subtotal,
            dto.TaxAmount,
            dto.ShippingAmount,
            dto.TotalAmount,
            dto.Currency);
}
