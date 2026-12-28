using MediatR;

namespace Torq.Application.Features.Orders.GetOrderInvoice;

/// <summary>Generates a PDF invoice for an order after enforcing ownership or admin role.</summary>
public sealed record GetOrderInvoiceQuery(Guid UserId, bool IsAdmin, Guid OrderId) : IRequest<(byte[] Content, string FileName)>;
