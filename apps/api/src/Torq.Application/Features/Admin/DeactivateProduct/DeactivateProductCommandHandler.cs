using MediatR;
using Torq.Application.Common.Interfaces;

namespace Torq.Application.Features.Admin.DeactivateProduct;

public sealed class DeactivateProductCommandHandler(IAdminService adminService)
    : IRequestHandler<DeactivateProductCommand>
{
    public Task Handle(DeactivateProductCommand request, CancellationToken cancellationToken) =>
        adminService.DeactivateProductAsync(
            request.ActorUserId,
            request.TraceId,
            request.ProductId,
            cancellationToken);
}
