namespace Torq.WebApi.Contracts.Admin;

/// <summary>Admin order summary returned by backoffice order listing and status transition endpoints.</summary>
public sealed record AdminOrderSummaryResponse(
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
