using Torq.Application.Common.Interfaces;

namespace Torq.WebApi.Extensions;

public static class CacheHeaderExtensions
{
    public const string HeaderName = "X-Cache";

    public static void SetCacheStatus(this HttpResponse response, CacheLookupStatus status)
    {
        response.Headers[HeaderName] = status switch
        {
            CacheLookupStatus.Hit => "HIT",
            CacheLookupStatus.Miss => "MISS",
            _ => "BYPASS"
        };
    }
}
