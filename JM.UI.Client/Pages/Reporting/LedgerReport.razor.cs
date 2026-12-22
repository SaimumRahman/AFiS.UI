using JM.UI.Entities.Model.Accounting_D;
using JM.UI.Entities.Model.Reporting_D;
using JM.UI.Entities.Model.Stores;
using JM.UI.Entities.Services;
using JM.UI.Service.Reports;
using JM.UI.Service.UnitOfWork;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JM.UI.Client.Pages.Reporting;

/// <summary>
/// Ledger Report: one parent ledger (and every account below it) between two
/// dates, with a per-branch running balance starting from the balance carried
/// before From Date. Rows come from the posted GL, described by their source
/// document (sales, expense, cash swap, branch loan, ...).
/// </summary>
public partial class LedgerReportComponent : PosComponentBase
{
    [Inject] public IServiceUnitOfWork _serviceUnitOfWork { get; set; } = default!;
    [Inject] public LedgerReportPdfService LedgerReportPdfService { get; set; } = default!;
    [Inject] public IJSRuntime JS { get; set; } = default!;

    [CascadingParameter] private Task<AuthenticationState> AuthStateTask { get; set; } = default!;

    // ── Filters ────────────────────────────────────────────────────────
    protected DateTime? FromDate { get; set; }
    protected DateTime? ToDate { get; set; }
    protected int? SelectedAccountId { get; set; }
    protected string? LedgerText { get; set; }

    // ── Parent ledger tree (same picker as Expense Entry) ─────────────
    protected List<AccountNode> LedgerTree { get; set; } = new();
    protected object? LedgerSelection { get; set; }
    protected bool IsLedgerOpen { get; set; }
    protected ElementReference ledgerTrigger;
    protected RadzenPopup ledgerPopup = default!;
    private DateTime _suppressOpenUntil = DateTime.MinValue;

    /// <summary>True while a just-closed popup must not be reopened by the same click.</summary>
    protected bool IsLedgerSuppressed => DateTime.UtcNow < _suppressOpenUntil;

    // ── Branch scope ───────────────────────────────────────────────────
    protected bool CanSelectAnyStore { get; set; }
    protected int UserStoreId { get; set; }
    protected string? UserStoreName { get; set; }
    protected int SelectedStoreId { get; set; }
    protected List<BranchOption> BranchOptions { get; set; } = new();

    protected string BranchScopeText
    {
        get
        {
            if (!CanSelectAnyStore)
                return UserStoreName ?? "My Branch";

            if (SelectedStoreId > 0)
                return BranchOptions.FirstOrDefault(o => o.StoreId == SelectedStoreId)?.Label
                       ?? $"Store {SelectedStoreId}";

            return "All Branches";
        }
    }

    // ── Result ─────────────────────────────────────────────────────────
    protected LedgerReportDTO? Report { get; set; }
    protected bool IsLoading { get; set; }
    protected bool IsPrinting { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await TokenService.InitializeTokenAsync();

        FromDate = AccountingReportOptions.CurrentFiscalYearStart();
        ToDate = AfisClock.CurrentBusinessDate;

        try
        {
            var access = await ResolveStoreAccessAsync();
            CanSelectAnyStore = access.CanSelectAnyStore;
            UserStoreId = access.UserStoreId;
            UserStoreName = access.UserStore?.Name;
            BuildBranchOptions(access.AllStores);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LedgerReport] Store access: {ex.Message}");
        }

        try
        {
            var accounts = await _serviceUnitOfWork.ChartOfAccountService.GetChartOfAccounts();
            LedgerTree = BuildAccountTree(accounts?.ToList() ?? new List<ChartOfAccountDTO>());
        }
        catch (Exception ex)
        {
            notificationService.Notify(NotificationSeverity.Error, "Error", "Could not load the chart of accounts: " + ex.Message);
        }
    }

    // ── Branch filter ──────────────────────────────────────────────────
    private void BuildBranchOptions(IEnumerable<StoreDTO>? stores)
    {
        var list = (stores ?? Enumerable.Empty<StoreDTO>())
            .Where(s => s != null)
            .OrderBy(s => s.Name)
            .ToList();

        if (!CanSelectAnyStore && UserStoreId > 0 && list.All(s => s.Id != UserStoreId))
        {
            list.Add(new StoreDTO { Id = UserStoreId, Name = UserStoreName ?? $"Store {UserStoreId}" });
        }

        BranchOptions = new List<BranchOption>();

        if (CanSelectAnyStore)
            BranchOptions.Add(new BranchOption { StoreId = 0, Label = "All Branches" });
        else
            list = list.Where(s => s.Id == UserStoreId).ToList();

        BranchOptions.AddRange(list.Select(s => new BranchOption { StoreId = s.Id, Label = s.Name }));

        if (!CanSelectAnyStore)
            SelectedStoreId = UserStoreId;
        else if (BranchOptions.All(o => o.StoreId != SelectedStoreId))
            SelectedStoreId = 0;
    }

    protected async Task OnBranchChanged(object? _)
    {
        StateHasChanged();
        if (SelectedAccountId.HasValue && Report != null)
            await LoadReport();
    }

    // ── Parent ledger picker ───────────────────────────────────────────
    private static List<AccountNode> BuildAccountTree(List<ChartOfAccountDTO> accounts)
    {
        var nodes = new Dictionary<int, AccountNode>();
        foreach (var a in accounts)
            nodes[a.AccountId] = new AccountNode { AccountId = a.AccountId, Code = a.Code, Name = a.Name, IsGroup = a.IsGroup };

        var roots = new List<AccountNode>();
        foreach (var a in accounts)
        {
            var node = nodes[a.AccountId];
            if (a.ParentId.HasValue && nodes.TryGetValue(a.ParentId.Value, out var parent))
                parent.Children.Add(node);
            else
                roots.Add(node);
        }

        return roots;
    }

    protected async Task ToggleLedger()
    {
        // Radzen closes this popup on any mousedown outside it (the trigger is
        // outside too), so a click on the field arrives as "close, then click".
        // Honour the close instead of reopening the panel immediately.
        if (IsLedgerSuppressed)
            return;

        // Decide from our own state, not from Radzen's toggle: the outside
        // close may not have been dispatched yet when this click handler runs,
        // and ToggleAsync would then reopen the panel instead of closing it.
        if (IsLedgerOpen)
        {
            IsLedgerOpen = false;
            await ledgerPopup.CloseAsync(ledgerTrigger);
            return;
        }

        IsLedgerOpen = true;
        await ledgerPopup.ToggleAsync(ledgerTrigger);

        // Radzen positions the panel from the trigger's viewport rect without
        // accounting for the app-wide body zoom, which pushed it off to the
        // bottom-left. Re-place it: under the field, same width, overlay only.
        try
        {
            await JS.InvokeVoidAsync("afisPlaceFloatingPopup", ledgerTrigger, ".lr-ledger-popup");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LedgerReport] Popup placement: {ex.Message}");
        }
    }

    protected void OnLedgerPopupClose()
    {
        IsLedgerOpen = false;
        _suppressOpenUntil = DateTime.UtcNow.AddMilliseconds(600);
    }

    protected async Task OnLedgerSelect()
    {
        if (!IsLedgerOpen) return;

        // Groups are selectable too: the report includes every descendant.
        if (LedgerSelection is AccountNode node)
        {
            SelectedAccountId = node.AccountId;
            LedgerText = node.Display;
        }

        IsLedgerOpen = false;
        await ledgerPopup.CloseAsync(ledgerTrigger);

        if (SelectedAccountId.HasValue)
            await LoadReport();
    }

    protected void ClearLedger()
    {
        SelectedAccountId = null;
        LedgerText = null;
        LedgerSelection = null;
        Report = null;
    }

    // ── Data ───────────────────────────────────────────────────────────
    protected async Task LoadReport()
    {
        if (SelectedAccountId is not int accountId)
        {
            notificationService.Notify(NotificationSeverity.Warning, "Ledger required", "Select a parent ledger first.");
            return;
        }

        IsLoading = true;
        StateHasChanged();
        try
        {
            int? storeId = CanSelectAnyStore
                ? (SelectedStoreId > 0 ? SelectedStoreId : null)
                : (UserStoreId > 0 ? UserStoreId : null);
            Report = await _serviceUnitOfWork.ReportingService.GetLedgerReport(
                null, FromDate, ToDate, accountId, storeId);

            if (Report.Rows.Count == 0)
                notificationService.Notify(NotificationSeverity.Info, "No transactions",
                    "Nothing was posted on this ledger in the selected period.");
        }
        catch (Exception ex)
        {
            Report = null;
            notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message);
        }
        finally
        {
            IsLoading = false;
            StateHasChanged();
        }
    }

    // ── PDF ────────────────────────────────────────────────────────────
    protected async Task PrintReport()
    {
        if (Report == null) return;

        try
        {
            IsPrinting = true;
            StateHasChanged();

            var pdf = LedgerReportPdfService.GenerateLedgerReport(
                Report,
                dateFrom: FromDate,
                dateTo: ToDate,
                printedBy: await ResolvePrintedByAsync(),
                branchScope: BranchScopeText);

            var fileName = $"LedgerReport_{Report.AccountCode}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            await JS.InvokeVoidAsync("downloadFileFromBytes", fileName, "application/pdf", pdf);

            notificationService.Notify(NotificationSeverity.Success, "Success", "Ledger report PDF generated.");
        }
        catch (Exception ex)
        {
            notificationService.Notify(NotificationSeverity.Error, "PDF failed", ex.Message);
        }
        finally
        {
            IsPrinting = false;
            StateHasChanged();
        }
    }

    private async Task<string> ResolvePrintedByAsync()
    {
        try
        {
            var state = await AuthStateTask;
            var name = state.User.Identity?.Name;
            if (!string.IsNullOrWhiteSpace(name))
                return name;
        }
        catch { /* fall through */ }

        return "-";
    }

    // ── Tree node ──────────────────────────────────────────────────────
    protected class AccountNode
    {
        public int AccountId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsGroup { get; set; }
        public List<AccountNode> Children { get; set; } = new();
        public string Display => $"{Code} - {Name}";
    }

    /// <summary>One row of the Branch filter; StoreId 0 means "All Branches".</summary>
    protected class BranchOption
    {
        public int StoreId { get; set; }
        public string Label { get; set; } = string.Empty;
    }
}
