using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Admin.CreateProduct;

public sealed class CreateProductCommandHandler(IAdminService adminService)
    : IRequestHandler<CreateProductCommand, ProductDetailDto>
{
    public Task<ProductDetailDto> Handle(CreateProductCommand request, CancellationToken cancellationToken) =>
        adminService.CreateProductAsync(
            request.ActorUserId,
            request.TraceId,
            request.Sku,
            request.Slug,
            request.Name,
            request.ShortDescription,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.CategoryId,
            request.BrandId,
            request.ImageUrl,
            request.ImageAlt,
            cancellationToken);
}
