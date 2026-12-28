using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Torq.Domain.Constants;
using Torq.Infrastructure.Persistence;
using Torq.IntegrationTests.Fixtures;
using Xunit;

namespace Torq.IntegrationTests;

[Collection(TorqIntegrationCollection.Name)]
[Trait("Category", "Integration")]
public sealed class CheckoutConcurrencyAndIdempotencyTests(TorqApiFactory factory)
{
    [Fact]
    public async Task ParallelCheckout_OnSingleStockItem_AllowsExactlyOneOrderAndNeverGoesNegative()
    {
        using var setupClient = factory.CreateClient();
        await setupClient.ResetStateAsync();
        var productId = await setupClient.GetProductIdBySlugAsync("makita-hr2470");

        var customerEmails = new[] { TorqTestClientExtensions.CustomerEmail, TorqTestClientExtensions.Customer2Email };
        var clients = new List<HttpClient>();
        try
        {
            for (var i = 0; i < customerEmails.Length; i++)
            {
                var c = factory.CreateClient();
                var (token, _) = await c.LoginAsync(customerEmails[i], testClientIp: $"10.0.2.{i + 1}");
                c.UseBearerToken(token);
                (await c.PostAsJsonAsync("/api/v1/cart/items", new { productId, quantity = 1 }))
                    .EnsureSuccessStatusCode();
                clients.Add(c);
            }

            var responses = await Task.WhenAll(clients.Select((c, idx) =>
            {
                var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/orders")
                {
                    Content = JsonContent.Create(TorqTestClientExtensions.ValidCheckoutPayload())
                };
                req.Headers.Add("Idempotency-Key", $"race-{idx}-{Guid.NewGuid():N}");
                return c.SendAsync(req);
            }));

            responses.Select(r => r.StatusCode).Should().BeEquivalentTo([HttpStatusCode.Created, HttpStatusCode.Conflict]);

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<TorqDbContext>();
            var product = await db.Products.AsNoTracking().SingleAsync(p => p.Id == productId);
            product.StockQuantity.Should().Be(0);
        }
        finally
        {
            foreach (var c in clients) c.Dispose();
        }
    }

    [Fact]
    public async Task Checkout_IdempotencyReplayAndPayloadMismatch_AreEnforced()
    {
        using var client = factory.CreateClient();
        await client.ResetStateAsync();
        var (token, _) = await client.LoginAsync(TorqTestClientExtensions.CustomerEmail, testClientIp: "10.0.3.1");
        client.UseBearerToken(token);

        var productId = await client.GetProductIdBySlugAsync("makita-hr2470");
        (await client.PostAsJsonAsync("/api/v1/cart/items", new { productId, quantity = 1 }))
            .EnsureSuccessStatusCode();

        var key = $"idem-{Guid.NewGuid():N}";
        using var req1 = new HttpRequestMessage(HttpMethod.Post, "/api/v1/orders")
        {
            Content = JsonContent.Create(TorqTestClientExtensions.ValidCheckoutPayload("card", "Kyiv"))
        };
        req1.Headers.Add("Idempotency-Key", key);
        var res1 = await client.SendAsync(req1);
        res1.StatusCode.Should().Be(HttpStatusCode.Created);
        var order1 = await res1.Content.ReadFromJsonAsync<JsonElement>();

        // Same key + same payload => replay header + same order id.
        using var req2 = new HttpRequestMessage(HttpMethod.Post, "/api/v1/orders")
        {
            Content = JsonContent.Create(TorqTestClientExtensions.ValidCheckoutPayload("card", "Kyiv"))
        };
        req2.Headers.Add("Idempotency-Key", key);
        var res2 = await client.SendAsync(req2);
        res2.StatusCode.Should().Be(HttpStatusCode.Created);
        res2.Headers.GetValues("X-Idempotent-Replay").Single().Should().Be("true");
        var order2 = await res2.Content.ReadFromJsonAsync<JsonElement>();
        order2.GetProperty("id").GetGuid().Should().Be(order1.GetProperty("id").GetGuid());

        // Same key + different payload => 422 mismatch.
        using var req3 = new HttpRequestMessage(HttpMethod.Post, "/api/v1/orders")
        {
            Content = JsonContent.Create(TorqTestClientExtensions.ValidCheckoutPayload("cod", "Lviv"))
        };
        req3.Headers.Add("Idempotency-Key", key);
        var res3 = await client.SendAsync(req3);
        res3.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var problem = await res3.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("errorCode").GetString().Should().Be(TorqErrorCodes.IdempotencyPayloadMismatch);
    }

    [Fact]
    public async Task AdminCancelOrder_AtomicallyRestoresStock()
    {
        using var client = factory.CreateClient();
        await client.ResetStateAsync();
        var productId = await client.GetProductIdBySlugAsync("makita-hr2470");

        var (custToken, _) = await client.LoginAsync(TorqTestClientExtensions.CustomerEmail, testClientIp: "10.0.4.1");
        client.UseBearerToken(custToken);
        (await client.PostAsJsonAsync("/api/v1/cart/items", new { productId, quantity = 1 }))
            .EnsureSuccessStatusCode();

        using var orderReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/orders")
        {
            Content = JsonContent.Create(TorqTestClientExtensions.ValidCheckoutPayload())
        };
        orderReq.Headers.Add("Idempotency-Key", $"cancel-{Guid.NewGuid():N}");
        var orderResp = await client.SendAsync(orderReq);
        orderResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var orderId = (await orderResp.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var (adminToken, _) = await client.LoginAsync(TorqTestClientExtensions.AdminEmail, testClientIp: "10.0.4.2");
        client.UseBearerToken(adminToken);
        var cancelResp = await client.PatchAsJsonAsync($"/api/v1/admin/orders/{orderId}/status", new { status = "cancelled" });
        cancelResp.StatusCode.Should().Be(HttpStatusCode.OK);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TorqDbContext>();
        var product = await db.Products.AsNoTracking().SingleAsync(p => p.Id == productId);
        product.StockQuantity.Should().Be(1);
    }
}
