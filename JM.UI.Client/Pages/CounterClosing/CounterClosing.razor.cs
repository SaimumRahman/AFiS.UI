using JM.UI.Entities.Model.CounterClosing;
using JM.UI.Entities.Model.Stores;
using JM.UI.Service.Reports;
using JM.UI.Service.UnitOfWork;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace JM.UI.Client.Pages.CounterClosing
{
    public partial class CounterClosingComponent : PosComponentBase, IDisposable
    {
        [Inject] public IServiceUnitOfWork _serviceUnitOfWork { get; set; } = default!;
        [Inject] public CounterClosingReportPdfService PdfService { get; set; } = default!;
        [Inject] public IJSRuntime JS { get; set; } = default!;

        protected RadzenDataGrid<CounterClosingSummaryRowDTO> TransactionsGrid = default!;
        protected RadzenDataGrid<CounterClosingDTO> HistoryGrid = default!;

        protected List<StoreDTO> Stores = new();
        protected List<CounterDTO> Counters = new();
        protected List<CounterClosingDTO> History = new();

        protected int? SelectedStoreId;
        protected int? SelectedCounterId;
        protected DateTime? SelectedBusinessDate;

        protected CounterClosingPreviewDTO? Preview;
        protected decimal? ActualCash;
        protected string? Note;
        protected List<CounterCashMovementDTO> ManualMovements = new();
        protected string NewMovementDirection = "OUT";
        protected decimal? NewMovementAmount;
        protected string? NewMovementReason;

        protected string? SearchText;

        protected bool IsLoading;
        protected bool IsSubmitting;
        protected bool IsLoadingHistory;
        protected bool IsStoreLocked;
        protected bool CanManageCounters;

        protected int CurrentUserId;
        protected string? CurrentUserName;

        protected CounterClosingDTO? ReopenTarget;
        protected string? ReopenReason;
        protected bool IsReopening;

        /* ── Totals (server-computed; client never recomputes) ───────────────── */

        protected decimal ManualCashIn => ManualMovements.Where(m => m.Direction == "IN").Sum(m => m.Amount);
        protected decimal ManualCashOut => ManualMovements.Where(m => m.Direction == "OUT").Sum(m => m.Amount);
        protected decimal ExpectedCash => (Preview?.ExpectedCash ?? 0)
            + ((Preview != null && !Preview.IsClosed) ? (ManualCashIn - ManualCashOut) : 0);

        protected decimal Difference => Math.Round((ActualCash ?? 0) - ExpectedCash, 2);

        protected bool HasDifference => ActualCash.HasValue && Difference != 0;

        protected string DifferenceColor => Difference < 0 ? "#c62828" : Difference > 0 ? "#ef6c00" : "#2e7d32";

        protected string DifferenceLabel => Difference < 0 ? "Shortage" : Difference > 0 ? "Overage" : "Matched";

        protected decimal PaymentTotal => Preview?.PaymentSummary?.Sum(p => p.Amount) ?? 0;

        protected bool CanAddManualMovements => Preview != null && !Preview.IsClosed && CanManageCounters;

        protected List<CounterCashLedgerRowDTO> TreasuryRows
            => Preview?.CashLedgerRows ?? new List<CounterCashLedgerRowDTO>();

        protected List<CounterClosingSummaryRowDTO> SummaryRows
            => Preview?.SummaryRows ?? new List<CounterClosingSummaryRowDTO>();

        protected decimal SummaryTotalPos => SummaryRows.Sum(r => r.PosSale);
        protected decimal SummaryTotalBooking => SummaryRows.Sum(r => r.Booking);
        protected decimal SummaryTotalDiscount => SummaryRows.Sum(r => r.Discount);
        protected decimal SummaryTotalNet => SummaryRows.Sum(r => r.NetTotal);
        protected decimal SummaryTotalMfs => SummaryRows.Sum(r => r.Mfs);
        protected decimal SummaryTotalBankPos => SummaryRows.Sum(r => r.BankPos);
        protected decimal SummaryTotalCash => SummaryRows.Sum(r => r.Cash);

        /* ── Lifecycle ───────────────────────────────────────────────────────── */

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await TokenService.InitializeTokenAsync();

                CurrentUserId = await GetLocalStorageInt("UserId");
                CurrentUserName = await GetStoredUserName();

                var localStoreId = await GetLocalStorageInt("StoreId");
                Stores = (await _serviceUnitOfWork.StoreService.GetStores())?.ToList() ?? new List<StoreDTO>();

                // "Admin" = a member of any group with IsSystem = 1 (the API
                // resolves this; UserId 1 is always included as a fallback).
                try
                {
                    CanManageCounters = await _serviceUnitOfWork.CounterClosingService
                        .CanManageCounters(CurrentUserId, CurrentUserName);
                }
                catch
                {
                    // A failed permission probe means no management access.
                    CanManageCounters = false;
                }

                // System-group admins may pick any branch; everyone else is
                // pinned to the store on their session.
                IsStoreLocked = localStoreId > 0 && !CanManageCounters;
                if (IsStoreLocked)
                    Stores = Stores.Where(s => s.Id == localStoreId).ToList();

                if (localStoreId > 0 && Stores.Any(s => s.Id == localStoreId))
                    SelectedStoreId = localStoreId;
                else
                    SelectedStoreId = Stores.FirstOrDefault()?.Id;

                await LoadCounters();
                await LoadHistory();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load failed", ex.Message, 5000);
            }
        }

        /* ── Data loading ────────────────────────────────────────────────────── */

        protected async Task OnStoreChanged()
        {
            SelectedCounterId = null;
            await LoadCounters();
            await LoadHistory();
        }

        protected async Task LoadCounters()
        {
            if (!SelectedStoreId.HasValue)
                return;

            try
            {
                IsLoading = true;
                Counters = (await _serviceUnitOfWork.CounterClosingService
                        .GetCounters(SelectedStoreId.Value))?.ToList() ?? new List<CounterDTO>();

                if (!SelectedCounterId.HasValue || !Counters.Any(c => c.Id == SelectedCounterId.Value))
                {
                    SelectedCounterId = Counters.FirstOrDefault(c => c.IsDefault)?.Id
                                        ?? Counters.FirstOrDefault()?.Id;
                }

                await LoadPreview();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Counters", ex.Message, 5000);
            }
            finally
            {
                IsLoading = false;
                StateHasChanged();
            }
        }

        protected async Task LoadPreview()
        {
            if (!SelectedStoreId.HasValue || !SelectedCounterId.HasValue)
            {
                Preview = null;
                return;
            }

            try
            {
                IsLoading = true;
                Preview = await _serviceUnitOfWork.CounterClosingService
                    .GetPreview(SelectedStoreId.Value, SelectedCounterId.Value, SelectedBusinessDate);

                ActualCash = null;
                Note = null;
                ManualMovements = new List<CounterCashMovementDTO>();
                NewMovementDirection = "OUT";
                NewMovementAmount = null;
                NewMovementReason = null;

                if (Preview == null)
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Not found",
                        "That counter does not belong to the selected store.", 5000);
                    return;
                }

                if (Preview.IsClosed)
                {
                    // Closed days are read-only: hydrate the stored reconciliation.
                    ActualCash = Preview.ActualCash;
                    Note = Preview.Note;
                    ManualMovements = Preview.CashMovements?.ToList() ?? new List<CounterCashMovementDTO>();
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Preview", ex.Message, 5000);
            }
            finally
            {
                IsLoading = false;
                StateHasChanged();
            }
        }

        protected async Task LoadHistory()
        {
            try
            {
                IsLoadingHistory = true;
                History = (await _serviceUnitOfWork.CounterClosingService
                        .GetHistory(null, SelectedStoreId, 50))?.ToList() ?? new List<CounterClosingDTO>();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "History", ex.Message, 5000);
            }
            finally
            {
                IsLoadingHistory = false;
                StateHasChanged();
            }
        }

        /* ── (cash movements no longer declared manually) ────────────────────── */
        /* ── Submit ──────────────────────────────────────────────────────────── */

        protected void AddManualMovement()
        {
            if (!CanAddManualMovements)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Not allowed",
                    "Only an administrator can add manual cash movements.", 4000);
                return;
            }
            if (!NewMovementAmount.HasValue || NewMovementAmount.Value <= 0)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Amount", "Enter an amount greater than zero.", 3000);
                return;
            }
            ManualMovements.Add(new CounterCashMovementDTO
            {
                Direction = NewMovementDirection == "IN" ? "IN" : "OUT",
                Amount = Math.Round(NewMovementAmount.Value, 2),
                Reason = string.IsNullOrWhiteSpace(NewMovementReason) ? null : NewMovementReason.Trim()
            });
            NewMovementAmount = null;
            NewMovementReason = null;
        }

        protected void RemoveManualMovement(CounterCashMovementDTO movement)
        {
            ManualMovements.Remove(movement);
        }

        protected async Task SubmitClosing()
        {
            if (Preview == null || !SelectedCounterId.HasValue || !SelectedStoreId.HasValue)
                return;

            if (Preview.IsClosed)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Already closed",
                    "This counter is already closed for that business day.", 5000);
                return;
            }

            if (Preview.PendingCount > 0)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Open drafts",
                    $"{Preview.PendingCount} draft sale(s) are still open on this counter. Complete or discard them first.", 6000);
                return;
            }

            if (Preview.UnpostedExpenseCount > 0)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Unposted vouchers",
                    $"{Preview.UnpostedExpenseCount} unposted voucher(s) exist for this business day. Post them from the Post Ledger page (or delete them) before closing.", 7000);
                return;
            }

            if (!ActualCash.HasValue)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Actual cash required",
                    "Enter the cash counted in the drawer.", 5000);
                return;
            }

            if (HasDifference && string.IsNullOrWhiteSpace(Note))
            {
                notificationService.Notify(NotificationSeverity.Warning, "Note required",
                    "A note is required when the counted cash differs from the expected cash.", 5000);
                return;
            }

            var confirm = await dialogService.Confirm(
                $"Close {Preview.CounterName} for business day {Preview.BusinessDate:dd-MMM-yyyy}?\n\n" +
                $"Opening: {Preview.OpeningCash:N2} | All income: {Preview.AllIncome:N2}\n" +
                $"Cash expenses: {Preview.CashExpense:N2} | Supplier cash: {Preview.SupplierCashOut:N2}\n" +
                $"Branch cash in: {Preview.OtherCashIn:N2} | Branch cash out: {Preview.OtherCashOut:N2}\n" +
                $"Manual in: {ManualCashIn:N2} | Manual out: {ManualCashOut:N2}\n" +
                $"BankPOS: {Preview.BankPosAmount:N2} | MFS: {Preview.MfsAmount:N2}\n" +
                $"Closing balance: {ExpectedCash:N2} | Counted: {ActualCash.Value:N2}\n\n" +
                "No new sale, return or edit will be allowed on this counter for that business day.",
                "Confirm day-end closing",
                new ConfirmOptions { OkButtonText = "Close counter", CancelButtonText = "Cancel" });

            if (confirm != true)
                return;

            try
            {
                IsSubmitting = true;
                StateHasChanged();

                var dto = new SubmitCounterCloseDTO
                {
                    StoreId = SelectedStoreId.Value,
                    CounterId = SelectedCounterId.Value,
                    BusinessDate = Preview.BusinessDate,
                    ActualCash = ActualCash.Value,
                    Note = string.IsNullOrWhiteSpace(Note) ? null : Note.Trim(),
                    ClosedBy = CurrentUserId,
                    ClosedByName = CurrentUserName,
                    CashMovements = ManualMovements
                        .Where(m => m.Amount > 0)
                        .Select(m => new CounterCashMovementDTO
                        {
                            Direction = m.Direction == "IN" ? "IN" : "OUT",
                            Amount = Math.Round(m.Amount, 2),
                            Reason = string.IsNullOrWhiteSpace(m.Reason) ? null : m.Reason.Trim()
                        }).ToList()
                };

                var result = await _serviceUnitOfWork.CounterClosingService.CloseCounter(dto);

                notificationService.Notify(
                    result.IsSuccessStatus ? NotificationSeverity.Success : NotificationSeverity.Error,
                    result.IsSuccessStatus ? "Counter closed" : "Closing failed",
                    result.Message, 6000);

                if (result.IsSuccessStatus)
                {
                    await LoadPreview();
                    await LoadHistory();
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Closing failed", ex.Message, 6000);
            }
            finally
            {
                IsSubmitting = false;
                StateHasChanged();
            }
        }

        /* ── Reopen (manager, audited) ───────────────────────────────────────── */

        protected void BeginReopen(CounterClosingDTO closing)
        {
            ReopenTarget = closing;
            ReopenReason = null;
        }

        protected void CancelReopen()
        {
            ReopenTarget = null;
            ReopenReason = null;
        }

        protected async Task ConfirmReopenClick()
        {
            if (ReopenTarget == null)
                return;

            if (string.IsNullOrWhiteSpace(ReopenReason) || ReopenReason.Trim().Length < 5)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Reason required",
                    "Enter a reopen reason of at least 5 characters.", 5000);
                return;
            }

            try
            {
                IsReopening = true;
                StateHasChanged();

                var dto = new ReopenCounterCloseDTO
                {
                    ClosingId = ReopenTarget.Id,
                    ReopenedBy = CurrentUserId,
                    ReopenedByName = CurrentUserName,
                    Reason = ReopenReason.Trim()
                };

                var result = await _serviceUnitOfWork.CounterClosingService.ReopenCounter(dto);

                notificationService.Notify(
                    result.IsSuccessStatus ? NotificationSeverity.Success : NotificationSeverity.Error,
                    result.IsSuccessStatus ? "Counter reopened" : "Reopen failed",
                    result.Message, 6000);

                if (result.IsSuccessStatus)
                {
                    var businessDate = ReopenTarget.BusinessDate;
                    CancelReopen();

                    // If the reopened day is the one on screen, reload it so the
                    // cash fields become editable again.
                    if (Preview != null && Preview.BusinessDate.Date == businessDate.Date)
                        await LoadPreview();

                    await LoadHistory();
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Reopen failed", ex.Message, 6000);
            }
            finally
            {
                IsReopening = false;
                StateHasChanged();
            }
        }

        protected void CancelReopenClick()
        {
            CancelReopen();
        }

        protected async Task OpenHistoryRow(CounterClosingDTO closing)
        {
            SelectedStoreId = closing.StoreId;
            await LoadCounters();
            SelectedCounterId = closing.CounterId;
            SelectedBusinessDate = closing.BusinessDate;
            await LoadPreview();
        }

        protected async Task RefreshClick()
        {
            await LoadPreview();
            await LoadHistory();
        }

        protected async Task StoreChanged()
        {
            SelectedCounterId = null;
            await LoadCounters();
            await LoadHistory();
        }

        protected async Task CounterChanged()
        {
            await LoadPreview();
        }

        protected async Task DatePickerChanged()
        {
            await LoadPreview();
        }

        protected async Task LoadDayClick()
        {
            await LoadPreview();
        }

        /* ── Counter master ──────────────────────────────────────────────────── */

        protected async Task OpenCounterManagement()
        {
            if (!SelectedStoreId.HasValue)
                return;

            var storeName = Stores.FirstOrDefault(s => s.Id == SelectedStoreId.Value)?.Name ?? string.Empty;

            var parameters = new Dictionary<string, object>
            {
                ["StoreId"] = SelectedStoreId.Value,
                ["StoreName"] = storeName,
                ["Stores"] = Stores,
                ["CurrentUserId"] = CurrentUserId,
                ["CurrentUserName"] = CurrentUserName ?? string.Empty,
                ["CanManage"] = CanManageCounters,
                ["IsAdmin"] = CanManageCounters
            };

            var changed = await dialogService.OpenAsync<JM.UI.Client.Pages.Dialog.CounterClosing.CounterManagementDialog>(
                "Manage counters",
                parameters,
                new DialogOptions
                {
                    Width = "900px",
                    Height = "auto",
                    CloseDialogOnOverlayClick = false,
                    Resizable = true,
                    Draggable = true
                });

            if (changed is bool hasChanges && hasChanges)
            {
                await LoadCounters();
                await LoadHistory();
            }
        }

        protected async Task ReloadHistoryClick()
        {
            await LoadHistory();
        }


        protected async Task ConfirmReopen()
        {
            if (ReopenTarget == null)
                return;

            if (string.IsNullOrWhiteSpace(ReopenReason) || ReopenReason.Trim().Length < 5)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Reason required",
                    "Enter a reopen reason of at least 5 characters.", 5000);
                return;
            }

            try
            {
                IsReopening = true;
                StateHasChanged();

                var dto = new ReopenCounterCloseDTO
                {
                    ClosingId = ReopenTarget.Id,
                    ReopenedBy = CurrentUserId,
                    ReopenedByName = CurrentUserName,
                    Reason = ReopenReason.Trim()
                };

                var result = await _serviceUnitOfWork.CounterClosingService.ReopenCounter(dto);

                notificationService.Notify(
                    result.IsSuccessStatus ? NotificationSeverity.Success : NotificationSeverity.Error,
                    result.IsSuccessStatus ? "Counter reopened" : "Reopen failed",
                    result.Message, 6000);

                if (result.IsSuccessStatus)
                {
                    var businessDate = ReopenTarget.BusinessDate;
                    CancelReopen();

                    // If the reopened day is the one on screen, reload it so the
                    // cash fields become editable again.
                    if (Preview != null && Preview.BusinessDate.Date == businessDate.Date)
                        await LoadPreview();

                    await LoadHistory();
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Reopen failed", ex.Message, 6000);
            }
            finally
            {
                IsReopening = false;
                StateHasChanged();
            }
        }

        /* ── Helpers ─────────────────────────────────────────────────────────── */

        private async Task<int> GetLocalStorageInt(string key)
        {
            try
            {
                var result = await _localStorage.GetAsync<string>(key);
                if (result.Success && int.TryParse(result.Value, out var parsed))
                    return parsed;
            }
            catch
            {
                // Storage is unavailable during prerender; treat as zero.
            }

            return 0;
        }

        private async Task<string?> GetStoredUserName()
        {
            try
            {
                var result = await _localStorage.GetAsync<string>("UserInfo");
                if (!result.Success || string.IsNullOrWhiteSpace(result.Value))
                    return null;

                using var doc = JsonDocument.Parse(result.Value);
                foreach (var property in doc.RootElement.EnumerateObject())
                {
                    if (property.Name.Equals("Username", StringComparison.OrdinalIgnoreCase)
                        || property.Name.Equals("UserName", StringComparison.OrdinalIgnoreCase))
                    {
                        return property.Value.GetString();
                    }
                }
            }
            catch
            {
                // Fall back to the user id shown in the header.
            }

            return null;
        }

        protected string StatusColor(CounterClosingDTO closing) =>
            closing.Status == "CLOSED" ? "#2e7d32" : "#ef6c00";

        protected string TransactionTypeColor(string type) => type switch
        {
            "Return" => "#c62828",
            "Exchange" => "#6a1b9a",
            _ => "#1565c0"
        };

        public void Dispose()
        {
            TransactionsGrid?.Dispose();
            HistoryGrid?.Dispose();
        }

        public class CashMovementRow
        {
            public string Direction { get; set; } = "OUT";
            public decimal? Amount { get; set; }
            public string? Reason { get; set; }
        }
    protected bool IsPrinting { get; set; }

    protected async Task PrintReport()
    {
        if (Preview == null) { notificationService.Notify(NotificationSeverity.Warning, "No Data", "Load a day first."); return; }
        IsPrinting = true;
        StateHasChanged();
        try
        {
            var pdfBytes = PdfService.Generate(Preview, CurrentUserName ?? "User");
            await JS.InvokeVoidAsync("downloadFileFromBytes", "DayClosingReport.pdf", "application/pdf", pdfBytes);
        }
        catch (Exception ex)
        {
            notificationService.Notify(NotificationSeverity.Error, "Error", "PDF generation failed: " + ex.Message);
        }
        finally { IsPrinting = false; StateHasChanged(); }
    }    }
}
