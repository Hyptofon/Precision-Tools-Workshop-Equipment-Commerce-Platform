using Torq.Application.Features.Orders.Dtos;

namespace Torq.WebApi.Contracts.Orders;

internal static class OrderMappings
{
    public static ShippingAddressDto ToDto(this ShippingAddressRequest request) =>
        new(
            request.RecipientName,
            request.Phone,
            request.City,
            request.StreetAddress,
            request.PostalCode);

    public static OrderSummaryResponse ToResponse(this OrderSummaryDto dto) =>
        new(
            dto.Id,
            dto.OrderNumber,
            dto.Status,
            dto.TotalAmount,
            dto.Currency,
            dto.ItemCount,
            dto.CreatedAt);

    public static OrderDetailResponse ToResponse(this OrderDetailDto dto) =>
        new(
            dto.Id,
            dto.OrderNumber,
            dto.Status,
            dto.Subtotal,
            dto.TaxAmount,
            dto.ShippingAmount,
            dto.TotalAmount,
            dto.Currency,
            new ShippingAddressResponse(
                dto.ShippingAddress.RecipientName,
                dto.ShippingAddress.Phone,
                dto.ShippingAddress.City,
                dto.ShippingAddress.StreetAddress,
                dto.ShippingAddress.PostalCode),
            dto.PaymentReference,
            $"/api/v1/orders/{dto.Id}/invoice",
            dto.Items.Select(i => new OrderItemResponse(
                i.Id,
                i.ProductId,
                i.ProductSku,
                i.ProductName,
                i.UnitPrice,
                i.Quantity,
                i.LineTotal)).ToList(),
            dto.CreatedAt);
}
