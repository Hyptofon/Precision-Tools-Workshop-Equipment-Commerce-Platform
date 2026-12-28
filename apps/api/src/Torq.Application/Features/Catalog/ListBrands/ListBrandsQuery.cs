using MediatR;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Catalog.ListBrands;

public sealed record ListBrandsQuery : IRequest<CachedResponseDto<IReadOnlyList<CatalogFacetDto>>>;
