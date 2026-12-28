using MediatR;
using Torq.Application.Common.Interfaces;

namespace Torq.Application.Features.Orders.GetOrderInvoice;

public sealed class GetOrderInvoiceQueryHandler(IOrderService orderService)
    : IRequestHandler<GetOrderInvoiceQuery, (byte[] Content, string FileName)>
{
    public Task<(byte[] Content, string FileName)> Handle(GetOrderInvoiceQuery request, CancellationToken cancellationToken) =>
        orderService.GenerateInvoicePdfAsync(request.UserId, request.IsAdmin, request.OrderId, cancellationToken);
}
