namespace Torq.WebApi.Contracts.Orders;

/// <summary>HTTP response summary for customer order history lists.</summary>
public sealed record OrderSummaryResponse(
    Guid Id,
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    string Currency,
    int ItemCount,
    DateTimeOffset CreatedAt);
