using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Entities;

namespace Torq.Infrastructure.Commerce;

/// <summary>Generates A4 PDF invoices via QuestPDF (Community license).</summary>
public sealed class QuestPdfInvoiceGenerator : IInvoicePdfGenerator
{
    static QuestPdfInvoiceGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generate(Order order, string customerEmail)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("TORQ — Precision Tools & Workshop Equipment")
                        .FontSize(18).Bold().FontColor(Colors.Grey.Darken4);
                    col.Item().PaddingTop(4).Text($"Invoice: {order.OrderNumber}")
                        .FontSize(12).SemiBold();
                    col.Item().Text($"Date (UTC): {order.CreatedAt:yyyy-MM-dd HH:mm:ss} UTC");
                    col.Item().Text($"Customer: {customerEmail}");
                    col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(16).Column(col =>
                {
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("SKU").Bold();
                            header.Cell().Text("Product").Bold();
                            header.Cell().AlignRight().Text("Qty").Bold();
                            header.Cell().AlignRight().Text("Unit Price").Bold();
                            header.Cell().AlignRight().Text("Line Total").Bold();
                        });

                        foreach (var item in order.Items)
                        {
                            table.Cell().PaddingVertical(4).Text(item.ProductSku);
                            table.Cell().PaddingVertical(4).Text(item.ProductName);
                            table.Cell().PaddingVertical(4).AlignRight().Text(item.Quantity.ToString());
                            table.Cell().PaddingVertical(4).AlignRight().Text($"{item.UnitPrice:F2} {order.Currency}");
                            table.Cell().PaddingVertical(4).AlignRight().Text($"{item.LineTotal:F2} {order.Currency}");
                        }
                    });

                    col.Item().PaddingTop(16).AlignRight().Column(totals =>
                    {
                        totals.Item().Text($"Subtotal: {order.Subtotal:F2} {order.Currency}");
                        totals.Item().Text($"Tax (VAT): {order.TaxAmount:F2} {order.Currency}");
                        totals.Item().Text($"Shipping: {order.ShippingAmount:F2} {order.Currency}");
                        totals.Item().PaddingTop(4).Text($"Total Amount: {order.TotalAmount:F2} {order.Currency}")
                            .FontSize(12).Bold();
                    });
                });

                page.Footer().AlignCenter().Text("Thank you for choosing TORQ — payment reference: " + order.PaymentReference)
                    .FontSize(9).FontColor(Colors.Grey.Darken1);
            });
        });

        return document.GeneratePdf();
    }
}
