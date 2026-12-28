using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Torq.Domain.Constants;
using Torq.IntegrationTests.Fixtures;
using Xunit;

namespace Torq.IntegrationTests;

[Collection(TorqIntegrationCollection.Name)]
[Trait("Category", "Integration")]
public sealed class CatalogCacheIntegrationTests(TorqApiFactory factory)
{
    [Fact]
    public async Task CatalogList_CachesInRedisAndInvalidatesVersionOnOrderCheckout()
    {
        using var client = factory.CreateClient();
        await client.ResetStateAsync();

        using var redis = await factory.ConnectRedisAsync();
        var db = redis.GetDatabase();

        // 1. First request misses cache and populates Redis.
        var first = await client.GetAsync("/api/v1/products?page=1&pageSize=12");
        first.EnsureSuccessStatusCode();
        first.Headers.GetValues("X-Cache").Single().Should().Be("MISS");

        var versionBefore = await db.StringGetAsync(TorqCacheKeys.CatalogVersion);

        // 2. Second identical request hits Redis cache.
        var second = await client.GetAsync("/api/v1/products?page=1&pageSize=12");
        second.EnsureSuccessStatusCode();
        second.Headers.GetValues("X-Cache").Single().Should().Be("HIT");

        // 3. Successful checkout increments torq:catalog:version and invalidates list keys.
        var (token, _) = await client.LoginAsync(TorqTestClientExtensions.CustomerEmail, testClientIp: "10.0.1.1");
        client.UseBearerToken(token);
        var productId = await client.GetProductIdBySlugAsync("makita-hr2470");
        (await client.PostAsJsonAsync("/api/v1/cart/items", new { productId, quantity = 1 }))
            .EnsureSuccessStatusCode();

        using var orderReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/orders")
        {
            Content = JsonContent.Create(TorqTestClientExtensions.ValidCheckoutPayload())
        };
        orderReq.Headers.Add("Idempotency-Key", $"cache-inv-{Guid.NewGuid():N}");
        var orderResp = await client.SendAsync(orderReq);
        orderResp.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        var versionAfter = await db.StringGetAsync(TorqCacheKeys.CatalogVersion);
        ((long)versionAfter).Should().BeGreaterThan((long)versionBefore);

        // 4. Catalog list misses cache again after version bump.
        var third = await client.GetAsync("/api/v1/products?page=1&pageSize=12");
        third.EnsureSuccessStatusCode();
        third.Headers.GetValues("X-Cache").Single().Should().Be("MISS");
        var body = await third.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").GetArrayLength().Should().BeGreaterThan(0);
    }
}
