using Torq.Application.Features.Orders.Dtos;

namespace Torq.Application.Common.Interfaces;

/// <summary>Result of processing a checkout request, indicating whether a saved idempotent response was replayed.</summary>
public sealed record CheckoutExecutionResult(OrderDetailDto Order, bool Replayed, int StatusCode);
