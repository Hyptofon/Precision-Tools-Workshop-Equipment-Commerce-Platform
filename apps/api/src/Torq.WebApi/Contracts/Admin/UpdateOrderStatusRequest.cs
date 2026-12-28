namespace Torq.WebApi.Contracts.Admin;

/// <summary>Request payload to transition an order to a new lifecycle status.</summary>
/// <param name="Status">Target status: <c>paid</c>, <c>processing</c>, <c>shipped</c>, <c>delivered</c>, or <c>cancelled</c>.</param>
public sealed record UpdateOrderStatusRequest(string Status);
