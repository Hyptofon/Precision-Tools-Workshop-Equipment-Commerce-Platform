namespace Torq.WebApi.Contracts.Orders;

/// <summary>HTTP response representation of an immutable order line item snapshot.</summary>
public sealed record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductSku,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);
