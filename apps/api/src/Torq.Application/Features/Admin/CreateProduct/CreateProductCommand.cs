using MediatR;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Admin.CreateProduct;

/// <summary>Command to create a new active catalog product and invalidate Redis catalog caches.</summary>
public sealed record CreateProductCommand(
    Guid ActorUserId,
    string TraceId,
    string Sku,
    string Slug,
    string Name,
    string ShortDescription,
    string Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    Guid BrandId,
    string ImageUrl,
    string ImageAlt) : IRequest<ProductDetailDto>;
