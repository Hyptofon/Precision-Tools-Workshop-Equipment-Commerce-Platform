using Torq.Infrastructure.Persistence;

namespace Torq.WebApi.Modules;

public static class DatabaseStartup
{
    public static async Task InitializeTorqDatabaseAsync(this WebApplication app)
    {
        const int maxAttempts = 10;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<TorqDbContext>();
                await db.Database.EnsureCreatedAsync();
                await TorqDataSeeder.SeedAsync(db);
                app.Logger.LogInformation("event=db_initialized attempt={Attempt}", attempt);
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                app.Logger.LogWarning(ex, "event=db_init_retry attempt={Attempt}", attempt);
                await Task.Delay(TimeSpan.FromSeconds(2));
            }
        }
    }
}
