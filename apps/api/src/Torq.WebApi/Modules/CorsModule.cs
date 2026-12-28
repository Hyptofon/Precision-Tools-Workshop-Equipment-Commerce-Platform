namespace Torq.WebApi.Modules;

public static class CorsModule
{
    public const string PolicyName = "TorqWeb";

    public static IServiceCollection AddTorqCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                policy.WithOrigins("http://localhost:3000", "http://localhost:13000", "http://web:3000")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()
                    .WithExposedHeaders("X-Cache", "X-Trace-Id", "Retry-After", "X-Idempotent-Replay");
            });
        });

        return services;
    }
}
