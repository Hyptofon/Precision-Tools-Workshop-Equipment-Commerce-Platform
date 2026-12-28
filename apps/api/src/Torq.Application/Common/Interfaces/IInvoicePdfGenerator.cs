using Torq.Domain.Entities;

namespace Torq.Application.Common.Interfaces;

/// <summary>Generates downloadable PDF invoice documents for completed orders.</summary>
public interface IInvoicePdfGenerator
{
    /// <summary>Renders a PDF invoice byte array for the given <paramref name="order"/>.</summary>
    byte[] Generate(Order order, string customerEmail);
}
