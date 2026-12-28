using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Admin.UpdateProduct;

public sealed class UpdateProductCommandHandler(IAdminService adminService)
    : IRequestHandler<UpdateProductCommand, ProductDetailDto>
{
    public Task<ProductDetailDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken) =>
        adminService.UpdateProductAsync(
            request.ActorUserId,
            request.TraceId,
            request.ProductId,
            request.ExpectedVersion,
            request.Name,
            request.ShortDescription,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.CategoryId,
            request.BrandId,
            request.ImageUrl,
            request.ImageAlt,
            request.IsActive,
            cancellationToken);
}
