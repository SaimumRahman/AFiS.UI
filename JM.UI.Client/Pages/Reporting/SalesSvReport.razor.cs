using JM.UI.DataService.DAL.SvConfig;
using JM.UI.Entities.Model.SvConfig;
using JM.UI.Entities.Services;
using JM.UI.Service.Reports;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Radzen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JM.UI.Client.Pages.Reporting;

// Sales SV Report: shows each day's SV Config target beside the flagged
// fully-paid sales totals and snapshotted group VAT.
public partial class SalesSvReportComponent : PosComponentBase
{
    [Inject] public ISvConfigRepository SvConfigRepo { get; set; } = default!;
    [Inject] public SalesSvReportPdfService PdfService { get; set; } = default!;
    [Inject] public IJSRuntime JS { get; set; } = default!;
    [CascadingParameter] private Task<AuthenticationState> AuthStateTask { get; set; } = default!;

    protected bool CanSelectAnyStore { get; set; }
    protected int UserStoreId { get; set; }
    protected List<SvConfigOptionsStoreModel> StoreOptions { get; set; } = new();
    protected int? SelectedStoreId { get; set; }

    protected DateTime? FromDate { get; set; }
    protected DateTime? ToDate { get; set; }

    protected bool IsLoading { get; set; }
    protected bool IsPrinting { get; set; }
    protected bool HasGenerated { get; set; }
    protected DateTime? GeneratedFrom { get; set; }
    protected DateTime? GeneratedTo { get; set; }
    protected string GeneratedBranchText { get; set; } = "";
    protected List<SalesSvDailyModel> Rows { get; set; } = new();

    protected string BranchScopeText
    {
        get
        {
            if (CanSelectAnyStore)
            {
                if (!SelectedStoreId.HasValue || SelectedStoreId.Value <= 0) return "All Branches";
                return StoreOptions.FirstOrDefault(s => s.Id == SelectedStoreId.Value)?.Name ?? "Branch";
            }
            return StoreOptions.FirstOrDefault(s => s.Id == UserStoreId)?.Name ?? "My Branch";
        }
    }

    protected override async Task OnInitializedAsync()
    {
        await TokenService.InitializeTokenAsync();
        var now = AfisClock.Now;
        FromDate = new DateTime(now.Year, now.Month, 1);
        ToDate = now.Date;

        try
        {
            var opts = await SvConfigRepo.GetOptionsAsync();
            if (opts != null)
            {
                CanSelectAnyStore = opts.IsAdmin;
                UserStoreId = opts.UserStoreId;
                StoreOptions = opts.Stores ?? new();
                SelectedStoreId = opts.IsAdmin ? null : opts.UserStoreId;
            }
        }
        catch (Exception ex)
        {
            notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message);
        }
    }

    protected static decimal Pct(SalesSvDailyModel r)
        => r.NetSales > 0 ? r.VatAmount / r.NetSales * 100m : 0m;

    protected async Task Generate()
    {
        if (!FromDate.HasValue || !ToDate.HasValue)
        {
            notificationService.Notify(NotificationSeverity.Warning, "Date required", "Select From and To dates.");
            return;
        }

        IsLoading = true;
        // Capture the values actually used for this generation (summary display only).
        GeneratedFrom = FromDate;
        GeneratedTo = ToDate;
        GeneratedBranchText = BranchScopeText;
        HasGenerated = true;
        try
        {
            int? storeId = CanSelectAnyStore ? SelectedStoreId : UserStoreId;
            Rows = await SvConfigRepo.GetSalesSvReportAsync(FromDate.Value, ToDate.Value, storeId);
        }
        catch (Exception ex)
        {
            Rows = new();
            notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message);
        }
        finally
        {
            IsLoading = false;
            StateHasChanged();
        }
    }

    protected async Task DownloadCsv()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Date,Branch,SV Target,Invoices,Net Sales,SV %,SV VAT Amount");
        foreach (var r in Rows)
        {
            sb.AppendLine($"{r.BusinessDate:yyyy-MM-dd},\"{r.StoreName.Replace("\"", "\"\"")}\",{r.SvTarget:0.00},{r.InvoiceCount},{r.NetSales:0.00},{Pct(r):0.00},{r.VatAmount:0.00}");
        }
        sb.AppendLine($"TOTAL,,{Rows.Sum(r => r.SvTarget):0.00},{Rows.Sum(r => r.InvoiceCount)},{Rows.Sum(r => r.NetSales):0.00},,{Rows.Sum(r => r.VatAmount):0.00}");
        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        var fileName = $"SalesSvReport_{AfisClock.Now:yyyyMMdd_HHmmss}.csv";
        await JS.InvokeVoidAsync("downloadFileFromBytes", fileName, "text/csv", bytes);
    }

    protected async Task PrintReport()
    {
        if (!Rows.Any()) return;
        try
        {
            IsPrinting = true;
            StateHasChanged();
            var printedBy = "-";
            try
            {
                var state = await AuthStateTask;
                if (!string.IsNullOrWhiteSpace(state.User.Identity?.Name)) printedBy = state.User.Identity!.Name!;
            }
            catch { }
            var pdf = PdfService.Generate(Rows, FromDate!.Value, ToDate!.Value, BranchScopeText, printedBy);
            var fileName = $"SalesSvReport_{AfisClock.Now:yyyyMMdd_HHmmss}.pdf";
            await JS.InvokeVoidAsync("downloadFileFromBytes", fileName, "application/pdf", pdf);
        }
        catch (Exception ex)
        {
            notificationService.Notify(NotificationSeverity.Error, "Failed", ex.Message);
        }
        finally
        {
            IsPrinting = false;
            StateHasChanged();
        }
    }
}
