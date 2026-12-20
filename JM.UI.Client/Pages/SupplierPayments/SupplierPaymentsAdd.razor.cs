using JM.UI.Entities.Model.Stores;
using JM.UI.Service.StoreAccess;
using JM.UI.Entities.Model.SupplierPayments;
using JM.UI.Entities.Model.Suppliers;
using JM.UI.Service.UnitOfWork;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JM.UI.Entities.Services;

namespace JM.UI.Client.Pages.SupplierPayments
{
    public partial class SupplierPaymentsAddComponent : AddEditPageBase
    {
        [Inject] public IServiceUnitOfWork _serviceUnitOfWork { get; set; } = default!;
        [Inject] public AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;
        [Inject] public IStoreAccessService StoreAccess { get; set; } = default!;
        [Parameter] public int Id { get; set; }

        protected SupplierPaymentDTO PaymentModel { get; set; } = new();
        protected IEnumerable<SupplierModelDTO> SuppliersList = new List<SupplierModelDTO>();
        protected IEnumerable<StoreDTO> StoresList = new List<StoreDTO>();

        // ── Payment source (cash / financial account / cheque) ──────────────
        protected string PaymentMode { get; set; } = "Cash";
        protected int? SelectedFinancialAccountId { get; set; }
        protected string? SelectedCashLedgerCode { get; set; }
        protected SupplierPaymentSourcesDTO? PaymentSources { get; set; }
        protected bool IsLoadingSources { get; set; }
        protected bool IsSaving { get; set; }

        protected int CurrentUserId { get; set; }
        protected int CurrentStoreId { get; set; }
        protected bool CanSelectAnyStore { get; set; }
        /// <summary>Resolved branch access rule for this user.</summary>
        protected StoreAccessResult? _storeAccess { get; set; }

        // ── Split payment (Cash + Petty + Bank/MFS legs) ─────────────────────
        protected bool IsSplit { get; set; }
        protected List<SplitPaymentLeg> SplitLegs { get; set; } = new();
        protected List<SplitSourceOption> SplitSources { get; set; } = new();

        public sealed class SplitPaymentLeg
        {
            public string SourceKey { get; set; } = string.Empty;
            public decimal Amount { get; set; }
        }

        public sealed class SplitSourceOption
        {
            public string Key { get; set; } = string.Empty;
            public string Display { get; set; } = string.Empty;
            public string LedgerCode { get; set; } = string.Empty;
            public int? FinancialAccountId { get; set; }
            public decimal Balance { get; set; }
        }

        protected List<PaymentModeOption> PaymentModes { get; } = new()
        {
            new("Cash", "Cash"),
            new("FinancialAccount", "Bank / MFS"),
            new("Cheque", "Cheque")
        };

        public sealed record PaymentModeOption(string Value, string Label);

        protected List<SupplierPaymentSourceDTO> CashLedgers
            => PaymentSources?.CashLedgers ?? new List<SupplierPaymentSourceDTO>();

        protected List<SupplierPaymentSourceDTO> FinancialAccounts
            => PaymentSources?.FinancialAccounts ?? new List<SupplierPaymentSourceDTO>();

        protected bool IsSystemGroupUser => PaymentSources?.IsSystemGroupUser ?? false;

        protected SupplierPaymentSourceDTO? SelectedSource =>
            PaymentMode == "Cash"
                ? CashLedgers.FirstOrDefault(x => x.LedgerCode == SelectedCashLedgerCode)
                : FinancialAccounts.FirstOrDefault(x => x.FinancialAccountId == SelectedFinancialAccountId);

        protected decimal AvailableBalance => SelectedSource?.Balance ?? 0m;

        protected bool IsPostDatedCheque =>
            PaymentMode == "Cheque"
            && PaymentModel.ChequeDate.HasValue
            && PaymentModel.ChequeDate.Value.Date > AfisClock.Today;

        protected bool IsInsufficient =>
            !IsPostDatedCheque
            && PaymentModel.PaymentAmount > 0
            && SelectedSource != null
            && AvailableBalance < PaymentModel.PaymentAmount;

        protected string SelectedLedgerText => SelectedSource == null
            ? "-"
            : $"{SelectedSource.LedgerName} ({SelectedSource.LedgerCode})";

        protected bool CanSave => IsSplit
            ? !IsSaving
                && PaymentModel.SupplierId > 0
                && PaymentModel.StoreId > 0
                && SplitTotal > 0
                && !SplitHasInvalidBalance
            : !IsSaving
                && PaymentModel.SupplierId > 0
                && PaymentModel.StoreId > 0
                && PaymentModel.PaymentAmount > 0
                && SelectedSource != null
                && (PaymentMode != "Cheque"
                    || (!string.IsNullOrWhiteSpace(PaymentModel.ChequeNo) && PaymentModel.ChequeDate.HasValue))
                && (IsPostDatedCheque || !IsInsufficient);

        protected override async Task OnInitializedAsync()
        {
            await TokenService.InitializeTokenAsync();

            CurrentUserId = await GetLocalStorageInt("UserId");
            CurrentStoreId = await GetLocalStorageInt("StoreId");
            await ResolveStoreSelectionPermissionAsync();

            await LoadDropdownsAsync();

            if (Id != 0)
            {
                var payment = await _serviceUnitOfWork.SupplierPaymentService.GetSupplierPaymentById(Id);
                if (payment != null)
                {
                    PaymentModel = payment;
                    InitializeModeFromModel();
                }
            }
            else
            {
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                PaymentModel.PaymentDate = AfisClock.Today;
                PaymentModel.PaymentMethod = "Cash";
                PaymentModel.UserName = authState.User.Identity?.Name ?? "System";
                PaymentModel.StoreId = CurrentStoreId;
                PaymentMode = "Cash";
            }

            await LoadPaymentSourcesAsync();
            ApplySourceSelection();
        }

        private async Task ResolveStoreSelectionPermissionAsync()
        {
            try
            {
                // One shared rule: a system-group user may pick any store, everyone
                // else is pinned to the store they signed in with.
                _storeAccess = await StoreAccess.ResolveAsync(CurrentUserId, CurrentStoreId);
                CanSelectAnyStore = _storeAccess.CanSelectAnyStore;
            }
            catch
            {
                // Fail closed: a failed lookup must not hand out cross-store visibility.
                _storeAccess = null;
                CanSelectAnyStore = false;
            }
        }

        private async Task LoadDropdownsAsync()
        {
            SuppliersList = await _serviceUnitOfWork.SupplierService.GetSuppliers()
                             ?? new List<SupplierModelDTO>();

            var stores = await _serviceUnitOfWork.StoreService.GetStores() ?? new List<StoreDTO>();
            StoresList = (_storeAccess?.AccessibleStores ?? stores)
                .Where(s => !string.Equals(s.Name?.Trim(), "Damaged", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private void InitializeModeFromModel()
        {
            var method = PaymentModel.PaymentMethod ?? "Cash";

            if (string.Equals(method, "Cheque", StringComparison.OrdinalIgnoreCase) || PaymentModel.ChequeDate.HasValue)
                PaymentMode = "Cheque";
            else if (string.Equals(method, "Cash", StringComparison.OrdinalIgnoreCase))
                PaymentMode = "Cash";
            else
                PaymentMode = "FinancialAccount";

            // Legacy cash rows were sometimes posted to a bank ledger because a stale
            // BankId was left on the form. Treat those as financial-account payments so
            // editing does not silently move the money to the cash ledger.
            if (PaymentMode == "Cash"
                && !string.IsNullOrWhiteSpace(PaymentModel.PaymentLedgerCode)
                && !PaymentModel.PaymentLedgerCode.StartsWith("1110", StringComparison.Ordinal))
            {
                PaymentMode = PaymentModel.ChequeDate.HasValue ? "Cheque" : "FinancialAccount";
            }

            PaymentModel.PaymentMethod = PaymentMode;
            SelectedFinancialAccountId = PaymentModel.FinancialAccountId;
            SelectedCashLedgerCode = PaymentMode == "Cash"
                ? (string.IsNullOrWhiteSpace(PaymentModel.PaymentLedgerCode) ? "111001" : PaymentModel.PaymentLedgerCode)
                : null;
        }

        private async Task LoadPaymentSourcesAsync()
        {
            PaymentSources = null;

            if (PaymentModel.StoreId <= 0)
                return;

            IsLoadingSources = true;
            try
            {
                PaymentSources = await _serviceUnitOfWork.SupplierPaymentService
                    .GetPaymentSources(PaymentModel.StoreId);
                BuildSplitSources();
            }
            catch (Exception ex)
            {
                notificationService.Notify(Radzen.NotificationSeverity.Error,
                    "Payment sources", $"Could not load cash / bank balances: {ex.Message}");
            }
            finally
            {
                IsLoadingSources = false;
            }
        }

        private void ApplySourceSelection()
        {
            if (PaymentMode == "Cash")
            {
                if (CashLedgers.Count == 0)
                {
                    SelectedCashLedgerCode = null;
                    return;
                }

                if (string.IsNullOrWhiteSpace(SelectedCashLedgerCode)
                    || CashLedgers.All(x => x.LedgerCode != SelectedCashLedgerCode))
                {
                    SelectedCashLedgerCode = CashLedgers
                        .FirstOrDefault(x => x.LedgerCode == "111001")?.LedgerCode
                        ?? CashLedgers[0].LedgerCode;
                }

                return;
            }

            // Only auto-pick on edit; on a new payment the user must choose.
            if (Id == 0)
                return;

            if (SelectedFinancialAccountId.HasValue
                && FinancialAccounts.Any(x => x.FinancialAccountId == SelectedFinancialAccountId))
            {
                return;
            }

            SelectedFinancialAccountId = FinancialAccounts
                .FirstOrDefault(x => string.Equals(x.LedgerCode, PaymentModel.PaymentLedgerCode,
                    StringComparison.OrdinalIgnoreCase))
                ?.FinancialAccountId;
        }

        protected async Task OnStoreChanged(object value)
        {
            if (PaymentModel.StoreId <= 0)
                return;

            SelectedFinancialAccountId = null;
            SelectedCashLedgerCode = null;

            await LoadPaymentSourcesAsync();
            ApplySourceSelection();
        }

        protected void OnModeChanged(object value)
        {
            var mode = value?.ToString() ?? "Cash";

            // Accept the legacy "Bank" label if an older row sends it.
            if (string.Equals(mode, "Bank", StringComparison.OrdinalIgnoreCase))
                mode = "FinancialAccount";

            PaymentMode = mode;
            PaymentModel.PaymentMethod = mode;

            if (mode == "Cash")
            {
                SelectedFinancialAccountId = null;
                PaymentModel.ChequeNo = null;
                PaymentModel.ChequeDate = null;
                if (string.IsNullOrWhiteSpace(SelectedCashLedgerCode))
                    SelectedCashLedgerCode = CashLedgers.FirstOrDefault()?.LedgerCode;
            }
            else
            {
                SelectedCashLedgerCode = null;
            }

            if (mode != "Cheque")
            {
                PaymentModel.ChequeNo = null;
                PaymentModel.ChequeDate = null;
            }

            StateHasChanged();
        }

        protected void OnCashLedgerChanged(object value)
        {
            SelectedCashLedgerCode = value?.ToString();
            StateHasChanged();
        }

        protected void OnFinancialAccountChanged(object value)
        {
            SelectedFinancialAccountId = int.TryParse(value?.ToString(), out var id) && id > 0
                ? id
                : null;
            StateHasChanged();
        }

        // ── Split payment helpers ────────────────────────────────────────────
        protected decimal SplitTotal => SplitLegs.Sum(x => x.Amount);

        protected bool SplitHasInvalidBalance => SplitLegs.Any(leg =>
        {
            var opt = SplitSources.FirstOrDefault(s => s.Key == leg.SourceKey);
            return opt != null && leg.Amount > opt.Balance;
        });

        protected string SplitStatus =>
            SplitHasInvalidBalance
                ? "One or more split methods exceed available balance"
                : "All payment method balances valid";

        protected void ToggleSplit(bool split)
        {
            IsSplit = split;
            if (split && SplitLegs.Count == 0)
                SplitLegs.Add(new SplitPaymentLeg { SourceKey = SplitSources.FirstOrDefault()?.Key ?? string.Empty, Amount = 0 });
            StateHasChanged();
        }

        protected void AddSplitLeg()
        {
            SplitLegs.Add(new SplitPaymentLeg { SourceKey = SplitSources.FirstOrDefault()?.Key ?? string.Empty, Amount = 0 });
        }

        protected void RemoveSplitLeg(int idx)
        {
            if (SplitLegs.Count > 1) SplitLegs.RemoveAt(idx);
        }

        protected decimal BalanceOfSource(string key)
            => SplitSources.FirstOrDefault(s => s.Key == key)?.Balance ?? 0m;

        private void BuildSplitSources()
        {
            var list = new List<SplitSourceOption>();
            foreach (var c in CashLedgers)
                list.Add(new SplitSourceOption
                {
                    Key = "cash:" + c.LedgerCode,
                    Display = c.CashDisplay,
                    LedgerCode = c.LedgerCode ?? string.Empty,
                    Balance = c.Balance
                });
            foreach (var f in FinancialAccounts)
                list.Add(new SplitSourceOption
                {
                    Key = "fa:" + f.FinancialAccountId,
                    Display = string.IsNullOrWhiteSpace(f.AccountNo) ? f.DisplayName : $"{f.DisplayName} ({f.AccountNo})",
                    LedgerCode = f.LedgerCode ?? string.Empty,
                    FinancialAccountId = f.FinancialAccountId,
                    Balance = f.Balance
                });
            SplitSources = list;

            // Keep each existing leg pointing at a valid source.
            foreach (var leg in SplitLegs)
            {
                if (SplitSources.All(s => s.Key != leg.SourceKey))
                    leg.SourceKey = SplitSources.FirstOrDefault()?.Key ?? string.Empty;
            }
        }

        protected async Task SavePayment(SupplierPaymentDTO payment)
        {
            if (!CanSave)
            {
                notificationService.Notify(Radzen.NotificationSeverity.Warning,
                    "Incomplete payment",
                    IsSplit
                        ? (SplitHasInvalidBalance
                            ? "One or more split legs exceed the available balance."
                            : "Select a supplier, store and at least one split leg with an amount.")
                        : (IsInsufficient
                            ? $"Insufficient balance in the selected account. Available {AvailableBalance:N2}."
                            : "Select a supplier, store, payment source and a valid amount."));
                return;
            }

            try
            {
                IsSaving = true;

                if (IsSplit)
                {
                    payment.PaymentMethod = "Split";
                    payment.PaymentAmount = SplitTotal;
                    payment.FinancialAccountId = null;
                    payment.PaymentLedgerCode = null;
                    payment.BankId = null;
                    payment.ChequeNo = null;
                    payment.ChequeDate = null;
                    payment.TransactionNo = null;
                    payment.PaymentLines = SplitLegs
                        .Where(leg => leg.Amount > 0)
                        .Select(leg =>
                        {
                            var opt = SplitSources.FirstOrDefault(s => s.Key == leg.SourceKey);
                            return new SupplierPaymentLineDTO
                            {
                                FinancialAccountId = opt?.FinancialAccountId,
                                LedgerCode = opt?.LedgerCode,
                                Amount = leg.Amount
                            };
                        })
                        .ToList();
                }
                else
                {
                    payment.PaymentMethod = PaymentMode;
                    payment.FinancialAccountId = PaymentMode == "Cash" ? null : SelectedFinancialAccountId;
                    payment.PaymentLedgerCode = PaymentMode == "Cash"
                        ? SelectedCashLedgerCode
                        : SelectedSource?.LedgerCode;

                    // BankId is derived server-side from the selected financial account, so a
                    // stale value from a previous mode can never redirect the ledger.
                    payment.BankId = null;

                    if (PaymentMode != "Cheque")
                    {
                        payment.ChequeNo = null;
                        payment.ChequeDate = null;
                    }

                    if (PaymentMode == "Cash")
                        payment.TransactionNo = null;

                    payment.PaymentLines = new List<SupplierPaymentLineDTO>();
                }

                if (string.IsNullOrWhiteSpace(payment.UserName))
                {
                    var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                    payment.UserName = authState.User.Identity?.Name ?? "System";
                }

                var result = await _serviceUnitOfWork.SupplierPaymentService
                    .SaveUpdateSupplierPayment(payment);

                if (result.IsSuccessStatus)
                {
                    notificationService.Notify(Radzen.NotificationSeverity.Success,
                        "Success", "Payment saved successfully");
                    NavigationManager.NavigateTo("/SupplierPaymentsList");
                }
                else
                {
                    notificationService.Notify(Radzen.NotificationSeverity.Error,
                        "Payment not saved", result.Message);
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(Radzen.NotificationSeverity.Error,
                    "Error", $"Failed to save payment: {ex.Message}");
            }
            finally
            {
                IsSaving = false;
            }
        }

        protected void Cancel()
        {
            NavigationManager.NavigateTo("/SupplierPaymentsList");
        }

        private async Task<int> GetLocalStorageInt(string key)
        {
            try
            {
                var result = await _localStorage.GetAsync<string>(key);
                return int.TryParse(result.Value, out var value) ? value : 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}
