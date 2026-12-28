namespace Torq.Application.Common.Interfaces;

/// <summary>Result wrapper combining an optional cached value with its lookup status.</summary>
public sealed record CacheReadResult<T>(T? Value, CacheLookupStatus Status);
