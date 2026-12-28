using MediatR;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Catalog.GetProductBySlug;

public sealed record GetProductBySlugQuery(string Slug) : IRequest<CachedResponseDto<ProductDetailDto>>;
