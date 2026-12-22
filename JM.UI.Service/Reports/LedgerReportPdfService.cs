using JM.UI.Entities.Model.Reporting_D;
using JM.UI.Entities.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Linq;

namespace JM.UI.Service.Reports;

/// <summary>
/// QuestPDF generator for the Ledger Report page: one parent ledger (and its
/// descendants) between two dates, with the per-branch running balance that
/// starts from the balance carried before From Date.
/// </summary>
public class LedgerReportPdfService
{
    public byte[] GenerateLedgerReport(
        LedgerReportDTO report,
        DateTime? dateFrom = null,
        DateTime? dateTo = null,
        string printedBy = "-",
        string branchScope = "All Branches")
        => BuildDocument(report, dateFrom, dateTo, printedBy, branchScope).GeneratePdf();

    public Document BuildDocument(
        LedgerReportDTO report,
        DateTime? dateFrom = null,
        DateTime? dateTo = null,
        string printedBy = "-",
        string branchScope = "All Branches")
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var data = report ?? new LedgerReportDTO();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(18);
                page.DefaultTextStyle(x => x.FontSize(8).FontFamily("Arial"));

                page.Header().Element(h => ComposeHeader(h, data, dateFrom, dateTo, branchScope));
                page.Content().Element(c => ComposeContent(c, data));
                page.Footer().Element(f => ComposeFooter(f, printedBy));
            });
        });
    }

    private void ComposeHeader(IContainer container, LedgerReportDTO report, DateTime? dateFrom, DateTime? dateTo, string branchScope)
    {
        container.Column(col =>
        {
            col.Item().AlignCenter().Text("ASIA FASHION").Bold().FontSize(12);
            col.Item().AlignCenter().Text("HOSSAIN PLAZA (1ST FLOOR), BANDARTILA, CHATTOGRAM.").FontSize(8.5f);
            col.Item().AlignCenter().Text("LEDGER REPORT").Bold().FontSize(10);

            var ledger = string.IsNullOrWhiteSpace(report.AccountCode)
                ? report.AccountName
                : $"{report.AccountCode} - {report.AccountName}";
            col.Item().AlignCenter().Text(ledger).FontSize(9);

            var range = (dateFrom.HasValue && dateTo.HasValue)
                ? $"{dateFrom:dd-MMM-yyyy}  TO  {dateTo:dd-MMM-yyyy}"
                : "ALL TIME";
            col.Item().AlignCenter().Text($"Period: {range}   |   Branch: {branchScope}").FontSize(8.5f);
        });
    }

    private void ComposeContent(IContainer container, LedgerReportDTO report)
    {
        container.PaddingTop(6).Column(col =>
        {
            col.Item().PaddingBottom(4).Row(row =>
            {
                row.RelativeItem().Text(t =>
                {
                    t.Span("Opening Balance: ").Bold();
                    t.Span(report.OpeningBalance.ToString("N2"));
                });
                if (report.BranchOpenings.Count > 0)
                {
                    row.RelativeItem().AlignRight().Text(
                        string.Join("   |   ", report.BranchOpenings.Select(o => $"{o.BranchCode}: {o.OpeningBalance:N2}")));
                }
            });

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1.1f); // Date
                    columns.RelativeColumn(0.7f); // Branch
                    columns.RelativeColumn(4.2f); // Details
                    columns.RelativeColumn(1.2f); // IN
                    columns.RelativeColumn(1.2f); // OUT
                    columns.RelativeColumn(1.4f); // Balance
                });

                table.Header(header =>
                {
                    void Head(string text, bool right = false)
                    {
                        var cell = header.Cell().Background("#e9ecef").PaddingVertical(3).PaddingHorizontal(3);
                        if (right) cell = cell.AlignRight();
                        cell.Text(text).Bold().FontSize(8);
                    }

                    Head("Date");
                    Head("Branch");
                    Head("Details");
                    Head("IN", right: true);
                    Head("OUT", right: true);
                    Head("Balance", right: true);
                });

                foreach (var row in report.Rows)
                {
                    table.Cell().BorderBottom(0.5f).BorderColor("#d0d0d0").PaddingVertical(2).PaddingHorizontal(3)
                        .Text(row.EntryDate.ToString("dd-MMM-yy"));
                    table.Cell().BorderBottom(0.5f).BorderColor("#d0d0d0").PaddingVertical(2).PaddingHorizontal(3)
                        .Text(row.BranchCode);
                    table.Cell().BorderBottom(0.5f).BorderColor("#d0d0d0").PaddingVertical(2).PaddingHorizontal(3)
                        .Text(row.Details);
                    table.Cell().BorderBottom(0.5f).BorderColor("#d0d0d0").PaddingVertical(2).PaddingHorizontal(3)
                        .AlignRight().Text(row.InAmount != 0 ? row.InAmount.ToString("N2") : "");
                    table.Cell().BorderBottom(0.5f).BorderColor("#d0d0d0").PaddingVertical(2).PaddingHorizontal(3)
                        .AlignRight().Text(row.OutAmount != 0 ? row.OutAmount.ToString("N2") : "");
                    table.Cell().BorderBottom(0.5f).BorderColor("#d0d0d0").PaddingVertical(2).PaddingHorizontal(3)
                        .AlignRight().Text(row.RunningBalance.ToString("N2")).Bold();
                }

                // Totals
                table.Cell().ColumnSpan(3).Background("#e9ecef").PaddingVertical(3).PaddingHorizontal(3)
                    .Text("Total").Bold();
                table.Cell().Background("#e9ecef").PaddingVertical(3).PaddingHorizontal(3)
                    .AlignRight().Text(report.TotalIn.ToString("N2")).Bold();
                table.Cell().Background("#e9ecef").PaddingVertical(3).PaddingHorizontal(3)
                    .AlignRight().Text(report.TotalOut.ToString("N2")).Bold();
                table.Cell().Background("#e9ecef").PaddingVertical(3).PaddingHorizontal(3)
                    .AlignRight().Text(report.ClosingBalance.ToString("N2")).Bold();

                table.Cell().ColumnSpan(5).Background("#dbeafe").PaddingVertical(3).PaddingHorizontal(3)
                    .AlignRight().Text("Closing Balance").Bold();
                table.Cell().Background("#dbeafe").PaddingVertical(3).PaddingHorizontal(3)
                    .AlignRight().Text(report.ClosingBalance.ToString("N2")).Bold();
            });

            if (report.Rows.Count == 0)
                col.Item().PaddingTop(8).AlignCenter().Text("No transactions found for the selected ledger and period.");
        });
    }

    private void ComposeFooter(IContainer container, string printedBy)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text($"Printed by: {printedBy}").FontSize(8f);
            row.RelativeItem().AlignRight().Text($"Printed on: {AfisClock.Now:dd-MMM-yyyy hh:mm tt}").FontSize(8f);
        });
    }
}
