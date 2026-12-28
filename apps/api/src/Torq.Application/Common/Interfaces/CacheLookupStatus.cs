namespace Torq.Application.Common.Interfaces;

/// <summary>Outcome of a cache-aside lookup, surfaced via the <c>X-Cache</c> HTTP response header.</summary>
public enum CacheLookupStatus
{
    Hit,
    Miss,
    Bypass
}
