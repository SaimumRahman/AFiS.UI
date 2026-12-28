using JM.UI.Entities.Model.SvConfig;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JM.UI.Service.Reports;

// Simple A4 landscape PDF for the Sales SV Report (daily target vs flagged sales/VAT).
public class SalesSvReportPdfService
{
    public byte[] Generate(
        IEnumerable<SalesSvDailyModel> rows,
        DateTime fromDate,
        DateTime toDate,
        string storeScope,
        string printedBy = "-")
        => BuildDocument(rows, fromDate, toDate, storeScope, printedBy).GeneratePdf();

    public Document BuildDocument(
        IEnumerable<SalesSvDailyModel> rows,
        DateTime fromDate,
        DateTime toDate,
        string storeScope,
        string printedBy = "-")
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var data = (rows ?? Enumerable.Empty<SalesSvDailyModel>()).ToList();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(18);
                page.DefaultTextStyle(x => x.FontSize(8).FontFamily("Arial"));
                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text("ASIA FASHION").Bold().FontSize(12);
                    col.Item().AlignCenter().Text("SALES SV REPORT").Bold().FontSize(10);
                    col.Item().AlignCenter().Text($"Period: {fromDate:dd-MMM-yyyy} TO {toDate:dd-MMM-yyyy}   |   Branch: {storeScope}").FontSize(8.5f);
                });
                page.Content().PaddingVertical(6).Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(1.2f);
                        c.RelativeColumn(2f);
                        c.RelativeColumn(1.2f);
                        c.RelativeColumn(0.9f);
                        c.RelativeColumn(1.3f);
                        c.RelativeColumn(1.0f);
                        c.RelativeColumn(1.2f);
                    });
                    table.Header(h =>
                    {
                        foreach (var title in new[] { "Date", "Branch", "SV Target", "Invoices", "Net Sales", "SV %", "SV VAT Amount" })
                            h.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten3).Border(0.5f).Padding(3).Text(title).Bold();
                    });
                    foreach (var r in data)
                    {
                        var pct = r.NetSales > 0 ? r.VatAmount / r.NetSales * 100m : 0m;
                        table.Cell().Border(0.5f).Padding(3).Text(r.BusinessDate.ToString("dd-MMM-yyyy"));
                        table.Cell().Border(0.5f).Padding(3).Text(r.StoreName);
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(r.SvTarget.ToString("N2"));
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(r.InvoiceCount.ToString());
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(r.NetSales.ToString("N2"));
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(pct.ToString("N2") + "%");
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(r.VatAmount.ToString("N2"));
                    }
                    if (data.Count > 0)
                    {
                        table.Cell().ColumnSpan(2).Border(0.5f).Padding(3).Text("TOTAL").Bold();
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(data.Sum(r => r.SvTarget).ToString("N2")).Bold();
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(data.Sum(r => r.InvoiceCount).ToString()).Bold();
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(data.Sum(r => r.NetSales).ToString("N2")).Bold();
                        table.Cell().Border(0.5f).Padding(3).Text("").Bold();
                        table.Cell().Border(0.5f).Padding(3).AlignRight().Text(data.Sum(r => r.VatAmount).ToString("N2")).Bold();
                    }
                });
                page.Footer().AlignRight().Text($"Printed by: {printedBy}   |   {DateTime.Now:dd-MMM-yyyy hh:mm tt}").FontSize(7.5f);
            });
        });
    }
}
