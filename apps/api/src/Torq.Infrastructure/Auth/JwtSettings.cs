using System.Text;
using Microsoft.Extensions.Configuration;

namespace Torq.Infrastructure.Auth;

/// <summary>JWT signing configuration bound from the <c>Jwt</c> section.</summary>
public sealed class JwtSettings
{
    public string Issuer { get; init; } = "torq-api";
    public string Audience { get; init; } = "torq-web";
    public string SigningKey { get; init; } = string.Empty;
    public int AccessTokenMinutes { get; init; } = 15;

    public static JwtSettings FromConfiguration(IConfiguration configuration)
    {
        var key = configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException("Jwt:SigningKey is not configured.");
        if (Encoding.UTF8.GetByteCount(key) < 32)
        {
            throw new InvalidOperationException("Jwt:SigningKey must be at least 32 bytes.");
        }

        return new JwtSettings
        {
            Issuer = configuration["Jwt:Issuer"] ?? "torq-api",
            Audience = configuration["Jwt:Audience"] ?? "torq-web",
            SigningKey = key,
            AccessTokenMinutes = configuration.GetValue("Jwt:AccessTokenMinutes", 15)
        };
    }
}
