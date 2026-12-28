using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Torq.Domain.Constants;
using Torq.IntegrationTests.Fixtures;
using Torq.WebApi.Auth;
using Xunit;

namespace Torq.IntegrationTests;

[Collection(TorqIntegrationCollection.Name)]
[Trait("Category", "Integration")]
public sealed class AuthRefreshReuseIntegrationTests(TorqApiFactory factory)
{
    [Fact]
    public async Task Refresh_ReusingSpentToken_ReturnsRefreshTokenReusedAndRevokesFamily()
    {
        // Disable automatic CookieContainer handling so each refresh sends the exact token under test.
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        await client.ResetStateAsync();

        var (_, initialRefresh) = await client.LoginAsync(TorqTestClientExtensions.CustomerEmail, testClientIp: "10.0.5.1");

        // 1. Rotate initial refresh token -> get replacement token.
        var rotateResp = await client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = initialRefresh });
        rotateResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var newCookie = rotateResp.Headers.GetValues("Set-Cookie")
            .First(v => v.StartsWith($"{AuthCookieService.RefreshCookieName}=", StringComparison.Ordinal));
        var rotatedRefresh = newCookie.Split(';')[0].Split('=', 2)[1];

        // 2. Replay spent token -> 401 REFRESH_TOKEN_REUSED.
        var reuseResp = await client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = initialRefresh });
        reuseResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var problem = await reuseResp.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("errorCode").GetString().Should().Be(TorqErrorCodes.RefreshTokenReused);

        // 3. Replacement token in the same family must now also be revoked.
        var revokedFamilyResp = await client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = rotatedRefresh });
        revokedFamilyResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
