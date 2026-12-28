namespace Torq.Application.Common.Interfaces;

/// <summary>
/// Resets PostgreSQL, Redis, and Mailpit to the deterministic QA seed state.
/// Registered in DI and mapped to <c>POST /api/v1/testing/reset</c> exclusively when <c>ASPNETCORE_ENVIRONMENT=Testing</c>.
/// </summary>
public interface ITestStateResetter
{
    /// <summary>Truncates tables, re-runs the deterministic seeder, flushes Redis, and clears Mailpit.</summary>
    Task ResetAsync(CancellationToken cancellationToken = default);
}
