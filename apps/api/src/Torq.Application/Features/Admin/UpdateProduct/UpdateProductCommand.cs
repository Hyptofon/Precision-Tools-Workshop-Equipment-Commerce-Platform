using MediatR;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Admin.UpdateProduct;

/// <summary>Command to update an existing catalog product guarded by optimistic concurrency (<see cref="ExpectedVersion"/>).</summary>
public sealed record UpdateProductCommand(
    Guid ActorUserId,
    string TraceId,
    Guid ProductId,
    long ExpectedVersion,
    string Name,
    string ShortDescription,
    string Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    Guid BrandId,
    string ImageUrl,
    string ImageAlt,
    bool IsActive) : IRequest<ProductDetailDto>;
