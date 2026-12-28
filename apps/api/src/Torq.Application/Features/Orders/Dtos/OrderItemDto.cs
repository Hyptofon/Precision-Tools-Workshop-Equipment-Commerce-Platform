namespace Torq.Application.Features.Orders.Dtos;

/// <summary>Immutable line item snapshot recorded at checkout time.</summary>
public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductSku,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);
