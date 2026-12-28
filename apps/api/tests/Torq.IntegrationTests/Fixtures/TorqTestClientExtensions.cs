using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Torq.WebApi.Auth;

namespace Torq.IntegrationTests.Fixtures;

public static class TorqTestClientExtensions
{
    public const string DefaultPassword = "TorqPassword123!";
    public const string CustomerEmail = "customer@torq.dev";
    public const string Customer2Email = "customer2@torq.dev";
    public const string AdminEmail = "admin@torq.dev";

    public static async Task ResetStateAsync(this HttpClient client)
    {
        var response = await client.PostAsync("/api/v1/testing/reset", null);
        response.EnsureSuccessStatusCode();
    }

    public static async Task<(string AccessToken, string RefreshToken)> LoginAsync(
        this HttpClient client,
        string email,
        string password = DefaultPassword,
        string? testClientIp = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/login")
        {
            Content = JsonContent.Create(new { email, password })
        };
        if (!string.IsNullOrEmpty(testClientIp))
        {
            request.Headers.Add("X-Test-Client-Ip", testClientIp);
        }

        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var doc = await response.Content.ReadFromJsonAsync<JsonElement>();
        var accessToken = doc.GetProperty("accessToken").GetString()!;
        var refreshCookie = response.Headers.GetValues("Set-Cookie")
            .First(v => v.StartsWith($"{AuthCookieService.RefreshCookieName}=", StringComparison.Ordinal));
        var refreshToken = refreshCookie.Split(';')[0].Split('=', 2)[1];
        return (accessToken, refreshToken);
    }

    public static void UseBearerToken(this HttpClient client, string accessToken)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }

    public static async Task<Guid> GetProductIdBySlugAsync(this HttpClient client, string slug)
    {
        var response = await client.GetAsync($"/api/v1/products/{slug}");
        response.EnsureSuccessStatusCode();
        var doc = await response.Content.ReadFromJsonAsync<JsonElement>();
        return doc.GetProperty("id").GetGuid();
    }

    public static object ValidCheckoutPayload(string paymentMethod = "card", string city = "Kyiv") => new
    {
        shippingAddress = new
        {
            recipientName = "QA Tester",
            phone = "+380501112233",
            city,
            streetAddress = "Khreshchatyk St, 10",
            postalCode = "01001"
        },
        paymentMethod
    };
}
