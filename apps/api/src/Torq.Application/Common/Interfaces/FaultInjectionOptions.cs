namespace Torq.Application.Common.Interfaces;

/// <summary>
/// QA fault-injection toggles bound from <c>QA_FAULT_*</c> environment variables.
/// Always forced to <c>false</c> outside <c>ASPNETCORE_ENVIRONMENT=Testing</c>.
/// </summary>
public sealed class FaultInjectionOptions
{
    /// <summary>Skips Redis cache invalidation on writes to verify stale-cache detection tests.</summary>
    public bool SkipRedisInvalidation { get; set; }

    /// <summary>Disables order-ownership checks to verify IDOR/BOLA security tests.</summary>
    public bool DisableOrderOwnership { get; set; }

    /// <summary>
    /// Bypasses the stock-sufficiency invariant normally enforced by
    /// <see cref="Torq.Domain.Entities.Product.DeductStock"/> to verify concurrency overselling tests.
    /// </summary>
    public bool AllowNegativeStock { get; set; }

    /// <summary>Omits image <c>alt</c> attributes and lowers CTA contrast to verify SEO, a11y, and visual tests.</summary>
    public bool BreakProductAltAndContrast { get; set; }

    /// <summary>Forces simulated payment gateway calls to return 502 to verify checkout rollback and cart preservation.</summary>
    public bool PaymentGateway500 { get; set; }
}
