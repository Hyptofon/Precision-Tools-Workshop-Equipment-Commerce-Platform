namespace Torq.Application.Features.Orders.Dtos;

/// <summary>Summary projection for customer order history lists.</summary>
public sealed record OrderSummaryDto(
    Guid Id,
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    string Currency,
    int ItemCount,
    DateTimeOffset CreatedAt);
