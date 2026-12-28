using Torq.Application.Common.Interfaces;

namespace Torq.Application.Features.Catalog.Dtos;

public sealed record CachedResponseDto<T>(T Data, CacheLookupStatus CacheStatus);
