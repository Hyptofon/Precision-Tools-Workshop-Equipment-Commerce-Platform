namespace Torq.Application.Features.Admin.Dtos;

/// <summary>Summary projection of an order for the Admin Backoffice listing and status updates.</summary>
public sealed record AdminOrderSummaryDto(
    Guid Id,
    string OrderNumber,
    Guid UserId,
    string CustomerEmail,
    string Status,
    decimal TotalAmount,
    string Currency,
    int ItemCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
