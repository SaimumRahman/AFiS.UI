using JM.UI.Client.Pages.Dialog.Common;
using JM.UI.Entities.Model.Stores;
using JM.UI.Entities.Model.Treasury;
using JM.UI.Entities.Services;
using JM.UI.Service.StoreAccess;
using JM.UI.Service.UnitOfWork;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Radzen;
using Radzen.Blazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JM.UI.Client.Pages.Accounting
{
    public partial class CashSwapComponent : PosComponentBase
    {
        [Inject] public IServiceUnitOfWork ServiceUnitOfWork { get; set; } = default!;
        [Inject] public IStoreAccessService StoreAccess { get; set; } = default!;

        protected int CurrentUserId { get; set; }
        protected int CurrentStoreId { get; set; }

        protected List<CashSwapRowDTO> Swaps { get; set; } = new();
        protected List<StoreDTO> Stores { get; set; } = new();
        /// <summary>Every branch, used by the To dropdown (not restricted).</summary>
        protected List<StoreDTO> AllStores { get; set; } = new();
        /// <summary>Admins (system group) may pick any From branch; others are pinned.</summary>
        protected bool CanSelectAnyStore { get; set; }
        protected IEnumerable<StoreDTO> ToStores => AllStores.Where(s => s.Id != FromStoreId);

        protected int FromStoreId { get; set; }
        protected int ToStoreId { get; set; }
        protected decimal Amount { get; set; }
        protected string Remarks { get; set; } = string.Empty;
        protected decimal FromBalance { get; set; }

        protected bool IsSending { get; set; }
        protected string? Message { get; set; }

        protected override async Task OnInitializedAsync()
        {
            CurrentUserId = await GetLocalStorageInt("UserId");
            CurrentStoreId = await GetLocalStorageInt("StoreId");
            if (CurrentStoreId <= 0) CurrentStoreId = 1;
            FromStoreId = CurrentStoreId;
            await LoadStores();
            await LoadFromBalance();
            await Load();
        }

        protected async Task OnFromStoreChanged(object value)
        {
            if (ToStoreId == FromStoreId)
                ToStoreId = 0;
            await LoadFromBalance();
        }

        private async Task LoadFromBalance()
        {
            try
            {
                var cash = await ServiceUnitOfWork.DailyExpenseService.GetAvailableCash(FromStoreId, 0, isPettyCash: false);
                FromBalance = cash?.AvailableCash ?? 0m;
            }
            catch
            {
                FromBalance = 0m;
            }
            StateHasChanged();
        }

        private async Task LoadStores()
        {
            try
            {
                var access = await StoreAccess.ResolveAsync(CurrentUserId, CurrentStoreId);
                CanSelectAnyStore = access.CanSelectAnyStore;

                bool NotDamaged(StoreDTO s) =>
                    !string.Equals(s.Name?.Trim(), "Damaged", StringComparison.OrdinalIgnoreCase);

                AllStores = access.AllStores.Where(NotDamaged).ToList();
                // From is the only restricted side: non-admins can only send from
                // their own branch, while To may be any other branch.
                Stores = access.AccessibleStores.Where(NotDamaged).ToList();
                if (!CanSelectAnyStore)
                    FromStoreId = CurrentStoreId;

                if (ToStoreId == 0 || ToStoreId == FromStoreId)
                    ToStoreId = ToStores.FirstOrDefault()?.Id ?? 0;
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message);
            }
        }

        private async Task<int> GetLocalStorageInt(string key)
        {
            try { var r = await _localStorage.GetAsync<string>(key); return int.TryParse(r.Value, out var v) ? v : 0; }
            catch { return 0; }
        }

        protected async Task Load()
        {
            try
            {
                Swaps = (await ServiceUnitOfWork.TreasuryService.ListCashSwapsAsync(CurrentStoreId))?.ToList() ?? new();
                StateHasChanged();
            }
            catch (Exception ex) { notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message); }
        }

        protected async Task Send()
        {
            if (FromStoreId == ToStoreId || Amount <= 0)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Validation", "Select different stores and a valid amount.");
                return;
            }
            IsSending = true;
            try
            {
                var req = new CashSwapSendRequestDTO
                {
                    FromStoreId = FromStoreId,
                    ToStoreId = ToStoreId,
                    UserId = CurrentUserId,
                    Amount = Amount,
                    Remarks = Remarks,
                    EntryDate = AfisClock.CurrentBusinessDate
                };
                var res = await ServiceUnitOfWork.TreasuryService.SendCashSwapAsync(req);
                if (res.Success)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Sent", res.Message);
                    Amount = 0; Remarks = string.Empty;
                    await Load();
                }
                else notificationService.Notify(NotificationSeverity.Error, "Failed", res.Message);
            }
            catch (Exception ex) { notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message); }
            finally { IsSending = false; StateHasChanged(); }
        }

        protected async Task Receive(CashSwapRowDTO row)
        {
            try
            {
                // The document's own branch travels with the request; the API
                // verifies the caller belongs to it (system-group users excepted).
                var res = await ServiceUnitOfWork.TreasuryService.ReceiveCashSwapAsync(new CashSwapActionRequestDTO { SwapId = row.SwapId, UserId = CurrentUserId, StoreId = row.ToStoreId });
                if (res.Success) { notificationService.Notify(NotificationSeverity.Success, "Received", res.Message); await Load(); }
                else notificationService.Notify(NotificationSeverity.Error, "Failed", res.Message);
            }
            catch (Exception ex) { notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message); }
        }

        protected async Task Reject(CashSwapRowDTO row)
        {
            try
            {
                var reason = await dialogService.OpenAsync<ReasonDialog>("Reject Cash Swap",
                    new Dictionary<string, object>
                    {
                        { "Title", $"Reject cash swap {row.SwapNo}" },
                        { "Message", $"The {row.Amount:N2} sent from {row.FromBranchCode} will be returned to the sender branch." },
                        { "ConfirmText", "Reject" }
                    },
                    new DialogOptions { Width = "420px" }) as string;

                if (string.IsNullOrWhiteSpace(reason)) return;

                var res = await ServiceUnitOfWork.TreasuryService.RejectCashSwapAsync(new CashSwapActionRequestDTO
                {
                    SwapId = row.SwapId,
                    UserId = CurrentUserId,
                    StoreId = row.ToStoreId,
                    Reason = reason
                });
                if (res.Success) { notificationService.Notify(NotificationSeverity.Success, "Rejected", res.Message); await Load(); }
                else notificationService.Notify(NotificationSeverity.Error, "Failed", res.Message);
            }
            catch (Exception ex) { notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message); }
        }

        protected async Task Cancel(CashSwapRowDTO row)
        {
            try
            {
                var res = await ServiceUnitOfWork.TreasuryService.CancelCashSwapAsync(new CashSwapActionRequestDTO { SwapId = row.SwapId, UserId = CurrentUserId, StoreId = row.FromStoreId });
                if (res.Success) { notificationService.Notify(NotificationSeverity.Success, "Cancelled", res.Message); await Load(); }
                else notificationService.Notify(NotificationSeverity.Error, "Failed", res.Message);
            }
            catch (Exception ex) { notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message); }
        }
    }
}
