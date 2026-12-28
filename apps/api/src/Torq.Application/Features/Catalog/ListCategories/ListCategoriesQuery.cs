using MediatR;
using Torq.Application.Features.Catalog.Dtos;

namespace Torq.Application.Features.Catalog.ListCategories;

public sealed record ListCategoriesQuery : IRequest<CachedResponseDto<IReadOnlyList<CatalogFacetDto>>>;
