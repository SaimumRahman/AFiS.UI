using JM.Infrastructure.Models;
using JM.UI.Client.Pages.Dialog;
using JM.UI.Client.Pages.Dialog.SalesPOS;
using JM.UI.Entities.Model.Colors;
using JM.UI.Entities.Model.CustomerDetails;
using JM.UI.Entities.Model.Employees;
using JM.UI.Entities.Model.MembershipType;
using JM.UI.Entities.Model.MesurementUnits;
using JM.UI.Entities.Model.SalesPOS;
using JM.UI.Entities.Model.FinancialAccounts;
using JM.UI.Entities.Model.Sizes;
using JM.UI.Entities.Model.Stores;
using JM.UI.Entities.Model.Shift;
using JM.UI.Service.UnitOfWork;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;
using JM.UI.Service.Reports;
using JM.UI.Entities.Services;

namespace JM.UI.Client.Pages.SalesPOS
{
    public partial class SalesPOSComponent : PosComponentBase, IDisposable
    {
        [Inject] public IServiceUnitOfWork _serviceUnitOfWork { get; set; } = default!;
        [Inject] public PosInvoicePdfService PosInvoicePdfService { get; set; } = default!;

        // ── Mode ──
        protected string _currentMode = "Sale";
        protected bool IsSaleMode => _currentMode == "Sale";
        protected bool IsBookingMode => _currentMode == "Booking";
        protected bool IsInvoicesMode => _currentMode == "Invoices";
        protected bool IsDraftMode => _currentMode == "Draft";
        protected int? EditingDraftSaleMasterId => (Sale?.SaleMasterId > 0 && Sale?.IsDraft == true) ? Sale.SaleMasterId : null;
        protected string PageTitle => $"Sales POS - {_currentMode}";

        // ── Lookup Data ──
        protected List<StoreDTO> Stores { get; set; } = new();
        protected List<ColorsDTO> Colors { get; set; } = new();
        protected List<SizesDTO> Sizes { get; set; } = new();
        protected List<CustomerDetailsDTO> Customers { get; set; } = new();
        protected List<MembershipTypeDTO> MembershipTypes { get; set; } = new();
        protected List<ShiftDTO> Shifts { get; set; } = new();

        // ── Sale State ──
        protected SaleMasterDTO Sale { get; set; } = new();
        protected List<SaleDetailDTO> CartItems { get; set; } = new();
        protected RadzenDataGrid<SaleDetailDTO> CartGrid = default!;

        // ── Barcode / Product Search ──
        protected string BarcodeInput { get; set; } = "";
        protected ProductSearchDTO? SearchedProduct { get; set; }

        // ── Invoices / Bookings / Drafts ──
        protected List<SaleSummaryDTO> Invoices { get; set; } = new();
        protected bool IsInvoicesLoading { get; set; }
        protected string InvoiceSearchText { get; set; } = string.Empty;
        protected List<SaleSummaryDTO> Bookings { get; set; } = new();
        protected bool IsBookingsLoading { get; set; }
        protected List<SaleSummaryDTO> Drafts { get; set; } = new();
        protected bool IsDraftsLoading { get; set; }
        protected Dictionary<int, List<SaleDetailDTO>> ExpandedInvoiceDetails { get; set; } = new();
        protected Dictionary<int, bool> ExpandedInvoiceLoading { get; set; } = new();

        protected List<SaleSummaryDTO> CurrentSalesList =>
            IsDraftMode ? Drafts : (IsBookingMode ? Bookings : Invoices);
        protected bool IsCurrentSalesListLoading =>
            IsDraftMode ? IsDraftsLoading : (IsBookingMode ? IsBookingsLoading : IsInvoicesLoading);

        // ── Customer ──
        protected List<CustomerDetailsDTO> AllCustomers { get; set; } = new();
        protected int SelectedCustomerId { get; set; }
        protected CustomerDetailsDTO? SelectedCustomer { get; set; }

        // Customer recorded on the invoice whose exchange credit was applied. Kept so
        // the finalise step can refuse to save if the cart customer was changed to a
        // different person after the exchange was applied.
        private int _exchangeInvoiceCustomerId;
        private string? _exchangeInvoiceCustomerName;
        private string? _exchangeInvoiceNo;

        // ── Customer Search ──
        protected string CustomerSearchText { get; set; } = "";
        protected List<CustomerDetailsDTO> FilteredCustomers =>
            string.IsNullOrWhiteSpace(CustomerSearchText) ? new() :
            AllCustomers.Where(c =>
                (!string.IsNullOrEmpty(c.Name) && c.Name.Contains(CustomerSearchText, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(c.Phone) && c.Phone.Contains(CustomerSearchText, StringComparison.OrdinalIgnoreCase))
            ).Take(10).ToList();

        // ── Employee ──
        protected List<EmployeeModelDTO> Employees { get; set; } = new();
        protected int SelectedEmployeeId { get; set; }
        protected string? SelectedEmployeeName { get; set; }

        // ── Computed Values ──
        protected decimal SubTotal => CartItems.Sum(c => c.TotalAmount);
        // VAT is per item (from its group) and is already folded into each line's
        // TotalAmount, so this is only the informational VAT breakdown of SubTotal.
        protected decimal CalculatedVat => CartItems.Sum(c => CalculateLineVat(c.Qty, c.UnitPrice, c.Vat));

        /// <summary>
        /// A discount is money, and discount money is always a whole taka rounded
        /// UP: a fractional discount is never truncated (150.20 becomes 151).
        /// Percentages are inputs and are never rounded.
        /// </summary>
        protected static decimal CeilDiscount(decimal value) => Math.Ceiling(Math.Max(value, 0));

        protected decimal InvoiceDiscountAmount
        {
            get
            {
                var raw = Sale.InvoiceDiscountType == "Percentage" && Sale.InvoiceDiscount.HasValue
                    ? SubTotal * (Sale.InvoiceDiscount.Value / 100m)
                    : Sale.InvoiceDiscount ?? 0;
                return CeilDiscount(raw);
            }
        }
        // ── Invoice discount limit (from the signed-in user's Group Role) ──
        // GroupsRole.MaxDiscount caps the invoice discount % this user may give.
        // NULL = no limit (user in no group, or the group sets no limit).
        protected int CurrentUserId { get; set; }

        /// <summary>Login name of the signed-in user (used for the invoice "Served by" line).</summary>
        protected string? CurrentUserName { get; set; }
        protected bool HasCounterAssigned { get; set; } = true;
        protected string? CounterWarning { get; set; }
        protected decimal? MaxInvoiceDiscountPercent { get; set; }

        // Effective invoice discount of the current cart as a percentage of SubTotal,
        // whichever mode the Percentage/Flat dropdown is in.
        protected decimal InvoiceDiscountPercent
        {
            get
            {
                if (Sale.InvoiceDiscountType == "Percentage")
                    return Sale.InvoiceDiscount ?? 0;
                return SubTotal > 0 ? (Sale.InvoiceDiscount ?? 0) / SubTotal * 100m : 0;
            }
        }

        protected bool IsInvoiceDiscountOverLimit =>
            MaxInvoiceDiscountPercent.HasValue && InvoiceDiscountPercent > MaxInvoiceDiscountPercent.Value;

        // SubTotal of cart lines that do NOT carry a campaign discount.
        // Customer/membership discount is only allowed on these lines.
        protected decimal NonCampaignSubTotal => CartItems.Where(i => !i.HasDiscount).Sum(c => c.TotalAmount);
        protected decimal MembershipDiscountAmount => SelectedCustomer != null
            ? CeilDiscount(NonCampaignSubTotal * (GetCustomerDiscountRate(SelectedCustomer) / 100m))
            : 0;

        // Campaign discount aggregated from the cart lines that carry one.
        // Flat discounts (DiscountTypeId == 2) are a per-unit amount;
        // percentage discounts are applied against the line's sale price.
        // The money total is rounded up to a whole taka like every discount.
        protected decimal CampaignDiscountAmount => CeilDiscount(CartItems
            .Where(i => i.HasDiscount && (i.Discount ?? 0) > 0)
            .Sum(i => i.DiscountTypeId == 2
                ? (i.Discount ?? 0) * i.Qty
                : i.UnitPrice * i.Qty * (i.Discount ?? 0) / 100m));

        // ── Discount → Customer rule ──
        // A bill that carries any discount (manual invoice discount, campaign /
        // product discount, or membership discount) must be tied to a customer so
        // the discount can be traced. The automatic paisa-to-discount rounding is
        // deliberately excluded: it happens on most bills and is not a discount
        // anybody grants.
        protected bool HasDiscountOnBill =>
            InvoiceDiscountAmount > 0 || CampaignDiscountAmount > 0 || MembershipDiscountAmount > 0;

        // When true (default), the manual invoice discount is divided equally across
        // cart items that don't already have a product-level discount.
        // When false, the discount stays at the bill level only (not pushed to lines)
        // and the Discount column becomes editable for manual per-item entry.
        protected bool DistributeInvoiceDiscountEqually { get; set; } = false;

        // True while a discount is on the bill and no customer has been picked.
        protected bool IsCustomerRequiredForDiscount => HasDiscountOnBill && SelectedCustomer == null;

        // When the cart contains items from a different store than the user's locked
        // store, a customer is mandatory so the cross-store sale can be traced.
        protected bool IsCrossStoreSale =>
            CartItems.Any() && Sale.StoreId.HasValue && Sale.StoreId.Value > 0
            && CartItems.First().StoreId.HasValue
            && CartItems.First().StoreId.Value != Sale.StoreId.Value;

        protected bool IsCustomerRequired => IsCustomerRequiredForDiscount || (IsCrossStoreSale && SelectedCustomer == null);

        // Exact payable of the current cart BEFORE the exchange credit is applied.
        // This is the Billing Summary "Net Payable" ceiling an exchange credit is
        // allowed to reach, so it must never include Sale.ExchangeAmount.
        protected decimal BillingTotalBeforeExchange
        {
            get
            {
                // Same whole-taka discount amounts the summary shows, so the
                // payable and the discount rows can never disagree.
                var net = SubTotal;
                net -= InvoiceDiscountAmount;
                net -= CampaignDiscountAmount;
                net -= MembershipDiscountAmount;
                // VAT is already included in each line's TotalAmount (and therefore
                // in SubTotal), so it must not be added again here.
                net += Sale.RoundingAmount ?? 0;
                return Math.Max(net, 0);
            }
        }

        // Exact payable before the paisa-to-discount rounding.
        protected decimal RawNetPayable
            => Math.Max(BillingTotalBeforeExchange - (Sale.ExchangeAmount ?? 0), 0);

        // Fractional paisa part of the payable is moved into the discount field
        // so the payable amount is always a whole taka (no paisa).
        protected decimal PaisaDiscount => Math.Round(RawNetPayable - Math.Floor(RawNetPayable), 2);

        protected decimal NetPayable => Math.Floor(RawNetPayable);

        protected bool IsSystemGroupUser { get; set; } = false;

        protected override async Task OnInitializedAsync()
        {
            NavigationGuard.IsGuardActive = true;
            await TokenService.InitializeTokenAsync();
            Sale = _serviceUnitOfWork.SaleService.CreateNew();
            await LoadLookupData();
            int localStoreId = await GetLocalStorageInt("StoreId");
            Sale.StoreId = localStoreId > 0 ? localStoreId : Stores.FirstOrDefault()?.Id;
            CurrentUserId = await GetLocalStorageInt("UserId");
            Sale.CreatedBy = CurrentUserId;
            CurrentUserName = await GetLocalStorageUserName();
            await LoadInvoiceDiscountLimit();
            await LoadSystemGroupFlag();
            // No invoice number is fetched here: the number is allocated by the API
            // at save time, inside the sale transaction. Fetching one on page load
            // consumed a sequence number for every visit and every cart reset.
            await LoadEmployeesByStore();
            await CheckCounterAssignment();
        }

        /// <summary>
        /// Store filter for the Invoices / Bookings / Draft tabs. A system-group user
        /// (GroupsRole.IsSystem = 1) gets null, meaning "every store"; everyone else is
        /// scoped to the store they are signed in at.
        /// </summary>
        private int? GetScopeStoreId() => IsSystemGroupUser ? (int?)null : Sale.StoreId;

        // "Admin" in AFiS means a member of any group whose GroupsRole.IsSystem = 1.
        // Editing an issued invoice (Invoices tab) is restricted to those users.
        private async Task LoadSystemGroupFlag()
        {
            try
            {
                IsSystemGroupUser = await _serviceUnitOfWork.UserGroupService
                    .GetSystemGroupCountByUserId(CurrentUserId) > 0;
            }
            catch (Exception ex)
            {
                // Never grant the right on a failure — default to hidden.
                IsSystemGroupUser = false;
                Console.WriteLine($"[DEBUG] LoadSystemGroupFlag failed: {ex.Message}");
            }
        }

        // Reads the Sales POS invoice discount cap from the group of the signed-in
        // user (Group Roles -> Maximum Discount). Failures are non-fatal: an
        // unavailable limit must never block the till, it just means "no cap".
        private async Task LoadInvoiceDiscountLimit()
        {
            try
            {
                MaxInvoiceDiscountPercent = await _serviceUnitOfWork.UserGroupService
                    .GetMaxDiscountByUserId(CurrentUserId);
            }
            catch (Exception ex)
            {
                MaxInvoiceDiscountPercent = null;
                Console.WriteLine($"[DEBUG] LoadInvoiceDiscountLimit failed: {ex.Message}");
            }
        }

        // Privilege gate for the "average purchase price" POS feature: only the
        // specific user 'bhuiya' and only while selling from the Head Office
        // branch (store name contains "Head Office" or code WH/HO).
        protected bool IsBhuiyaHeadOfficePriceAccess =>
            string.Equals(CurrentUserName, "bhuiya", StringComparison.OrdinalIgnoreCase)
            && Sale.StoreId.HasValue
            && IsHeadOfficeStore(Sale.StoreId.Value);

        protected bool IsHeadOfficeStore(int storeId)
        {
            var store = Stores.FirstOrDefault(s => s.Id == storeId);
            if (store == null) return false;
            var name = store.Name ?? string.Empty;
            var code = store.Code ?? string.Empty;
            return name.Contains("Head Office", StringComparison.OrdinalIgnoreCase)
                || string.Equals(code, "WH", StringComparison.OrdinalIgnoreCase)
                || string.Equals(code, "HO", StringComparison.OrdinalIgnoreCase);
        }
        private async Task<int> GetLocalStorageInt(string key)
        {
            try
            {
                var result = await _localStorage.GetAsync<string>(key);
                if (result.Success && !string.IsNullOrEmpty(result.Value))
                {
                    if (int.TryParse(result.Value, out int parsed) && parsed > 0)
                        return parsed;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] GetLocalStorageInt('{key}') failed: {ex.Message}");
            }

            return 0;
        }

        /// <summary>
        /// The signed-in user's login name, read from the "UserInfo" blob stored at
        /// sign-in. Only a fallback: an invoice printed straight after saving has no
        /// server-resolved creator name yet, while a re-opened invoice does.
        /// </summary>
        private async Task<string?> GetLocalStorageUserName()
        {
            try
            {
                var result = await _localStorage.GetAsync<string>("UserInfo");
                if (result.Success && !string.IsNullOrWhiteSpace(result.Value))
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(result.Value);
                    if (doc.RootElement.TryGetProperty("Username", out var name) ||
                        doc.RootElement.TryGetProperty("UserName", out name))
                    {
                        var value = name.GetString();
                        if (!string.IsNullOrWhiteSpace(value)) return value;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] GetLocalStorageUserName failed: {ex.Message}");
            }

            return null;
        }
        protected List<string> PaymentTypeOptions { get; set; } = new() { "Cash", "MFS", "Card" };
        protected List<string> DiscountTypeOptions { get; set; } = new() { "Percentage", "Flat" };

        private async Task CheckCounterAssignment()
        {
            HasCounterAssigned = true;
            CounterWarning = null;
            if (!Sale.StoreId.HasValue || Sale.StoreId.Value <= 0) return;

            try
            {
                var counters = (await _serviceUnitOfWork.CounterClosingService.GetCounters(Sale.StoreId.Value))?.ToList();
                HasCounterAssigned = counters != null && counters.Any(c => c.IsActive);
                if (!HasCounterAssigned)
                {
                    CounterWarning = "You cannot make a sale because no counter is assigned to your store. Please contact an administrator to assign a counter.";
                    notificationService.Notify(NotificationSeverity.Error, "No Counter Assigned", CounterWarning, 10000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] CheckCounterAssignment failed: {ex.Message}");
            }
        }

        private bool EnsureCounterAssigned()
        {
            if (HasCounterAssigned) return true;
            notificationService.Notify(NotificationSeverity.Error, "No Counter Assigned",
                CounterWarning ?? "You cannot make a sale because no counter is assigned to your store.", 8000);
            return false;
        }

        protected async Task LoadLookupData()
        {
            try
            {
                var storeTask = _serviceUnitOfWork.StoreService.GetStores();
                var colorTask = _serviceUnitOfWork.ColorsService.GetColorss();
                var sizeTask = _serviceUnitOfWork.SizesService.GetSizess();
                var shiftTask = _serviceUnitOfWork.ShiftService.GetShift();
                var allCustomers = _serviceUnitOfWork.CustomerDetailsService.GetAllCustomers();
                var membershipTask = _serviceUnitOfWork.MembershipTypeService.GetAll();
                await Task.WhenAll(storeTask, colorTask, sizeTask, shiftTask, allCustomers, membershipTask);

                Stores = (storeTask.Result ?? new List<StoreDTO>()).ToList();
                Colors = (colorTask.Result ?? new List<ColorsDTO>()).ToList();
                Sizes = (sizeTask.Result ?? new List<SizesDTO>()).ToList();
                Shifts = (shiftTask.Result ?? new List<ShiftDTO>()).ToList();
                AllCustomers = (allCustomers.Result ?? new List<CustomerDetailsDTO>()).ToList();
                MembershipTypes = (membershipTask.Result ?? new List<MembershipTypeDTO>()).ToList();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load Failed",
                    $"Failed to load lookup data: {ex.Message}", 4000);
            }
        }

        // Tab classes
        protected string SaleTabClass => $"mode-tab{(IsSaleMode ? " active" : "")}";
        protected string BookingTabClass => $"mode-tab{(IsBookingMode ? " active" : "")}";
        protected string InvoicesTabClass => $"mode-tab{(IsInvoicesMode ? " active" : "")}";
        protected string DraftTabClass => $"mode-tab{(IsDraftMode ? " active" : "")}";
        protected string CartTabClass => $"tab-btn{(IsSaleMode ? " active" : "")}";
        protected string BookingListTabClass => $"tab-btn{(IsBookingMode ? " active" : "")}";
        protected string InvoiceListTabClass => $"tab-btn{(IsInvoicesMode ? " active" : "")}";
        protected string DraftListTabClass => $"tab-btn{(IsDraftMode ? " active" : "")}";

        protected async Task SwitchMode(string mode)
        {
            _currentMode = mode;
            switch (mode)
            {
                case "Invoices":
                    await LoadInvoices();
                    break;
                case "Booking":
                    await LoadBookings();
                    break;
                case "Draft":
                    await LoadDrafts();
                    break;
            }
        }

        protected Task SwitchToSale() => SwitchMode("Sale");
        protected Task SwitchToBooking() => SwitchMode("Booking");
        protected Task SwitchToInvoices() => SwitchMode("Invoices");
        protected Task SwitchToDraft() => SwitchMode("Draft");
        protected void SetSaleMode() { _currentMode = "Sale"; }
        protected async Task SetBookingMode()
        {
            if (_currentMode != "Booking")
            {
                _currentMode = "Booking";
                await LoadBookings();
            }
            else
            {
                _currentMode = "Booking";
            }
        }
        protected async Task SetInvoicesMode()
        {
            if (_currentMode != "Invoices")
            {
                _currentMode = "Invoices";
                await LoadInvoices();
            }
            else
            {
                _currentMode = "Invoices";
            }
        }
        protected async Task SetDraftMode()
        {
            if (_currentMode != "Draft")
            {
                _currentMode = "Draft";
                await LoadDrafts();
            }
            else
            {
                _currentMode = "Draft";
            }
        }

        protected async Task LoadInvoices()
        {
            try
            {
                IsInvoicesLoading = true;
                // A member of any group with GroupsRole.IsSystem = 1 sees every store's
                // invoices for today; everyone else is limited to their own store.
                var storeId = GetScopeStoreId();
                var today = AfisClock.CurrentBusinessDate;

                var all = await _serviceUnitOfWork.SaleService.GetInvoices(today, storeId);
                Invoices = (all ?? new List<SaleSummaryDTO>()).OrderByDescending(i => i.CreatedDate).ToList();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load Failed",
                    $"Error loading invoices: {ex.Message}", 4000);
            }
            finally
            {
                IsInvoicesLoading = false;
            }
        }

        protected async Task SearchInvoices()
        {
            if (string.IsNullOrWhiteSpace(InvoiceSearchText))
            {
                await LoadInvoices();
                return;
            }

            try
            {
                IsInvoicesLoading = true;
                var storeId = GetScopeStoreId();

                var results = await _serviceUnitOfWork.SaleService.SearchInvoices(InvoiceSearchText.Trim(), storeId);
                Invoices = (results ?? new List<SaleSummaryDTO>()).ToList();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Search Failed",
                    $"Error searching invoices: {ex.Message}", 4000);
            }
            finally
            {
                IsInvoicesLoading = false;
            }
        }

        protected async Task LoadBookings()
        {
            try
            {
                IsBookingsLoading = true;
                var all = await _serviceUnitOfWork.SaleService.GetBookingSales(GetScopeStoreId());
                Bookings = (all ?? new List<SaleSummaryDTO>()).ToList();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load Failed",
                    $"Error loading bookings: {ex.Message}", 4000);
            }
            finally
            {
                IsBookingsLoading = false;
            }
        }

        protected async Task LoadDrafts()
        {
            try
            {
                IsDraftsLoading = true;
                var all = await _serviceUnitOfWork.SaleService.GetDraftSales(GetScopeStoreId());
                Drafts = (all ?? new List<SaleSummaryDTO>()).ToList();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load Failed",
                    $"Error loading drafts: {ex.Message}", 4000);
            }
            finally
            {
                IsDraftsLoading = false;
            }
        }

        protected async Task OnInvoiceRowExpand(SaleSummaryDTO invoice)
        {
            if (invoice == null) return;
            if (ExpandedInvoiceDetails.ContainsKey(invoice.SaleMasterId)) return;

            ExpandedInvoiceLoading[invoice.SaleMasterId] = true;
            try
            {
                var sale = await _serviceUnitOfWork.SaleService.GetSaleById(invoice.SaleMasterId);
                ExpandedInvoiceDetails[invoice.SaleMasterId] = sale?.SaleDetails ?? new List<SaleDetailDTO>();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load Failed",
                    $"Error loading invoice details: {ex.Message}", 4000);
            }
            finally
            {
                ExpandedInvoiceLoading[invoice.SaleMasterId] = false;
            }
        }

        protected async Task DownloadInvoice(SaleSummaryDTO invoice)
        {
            if (invoice == null) return;

            // A draft is not an issued invoice: it has no printable document. This also
            // covers a draft row that leaks into another list while the draft list is not
            // the active tab.
            if (IsDraftMode || invoice.IsDraft == true)
            {
                notificationService.Notify(NotificationSeverity.Info, "Draft",
                    $"Draft {invoice.InvoiceNo} has no invoice to print.", 3500);
                return;
            }

            try
            {
                var sale = await _serviceUnitOfWork.SaleService.GetSaleById(invoice.SaleMasterId);
                if (sale == null || sale.SaleDetails == null || sale.SaleDetails.Count == 0)
                {
                    notificationService.Notify(NotificationSeverity.Error, "Download Failed",
                        $"Invoice {invoice.InvoiceNo} not found.", 4000);
                    return;
                }
                await DownloadPosInvoice(sale);
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Download Failed",
                    $"Error downloading invoice: {ex.Message}", 4000);
            }
        }

        protected async Task EditInvoice(SaleSummaryDTO invoice)
        {
            if (invoice == null) return;

            // Editing an already-issued invoice is restricted to users in a group with
            // GroupsRole.IsSystem = 1. Drafts stay editable for everyone, since that is
            // how a held sale is resumed.
            if (IsInvoicesMode && !IsSystemGroupUser)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Not Allowed",
                    "You are not allowed to edit an issued invoice. Please contact an administrator.", 4500);
                return;
            }
            if (IsBookingMode && !IsSystemGroupUser)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Not Allowed",
                    "You are not allowed to edit a booking. Please contact an administrator.", 4500);
                return;
            }

            try
            {
                var sale = await _serviceUnitOfWork.SaleService.GetSaleById(invoice.SaleMasterId);
                if (sale == null)
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Not Found",
                        $"Invoice {invoice.InvoiceNo} not found", 3000);
                    return;
                }

                _currentMode = "Sale";
                CartItems.Clear();
                if (sale.SaleDetails != null)
                {
                    foreach (var d in sale.SaleDetails)
                    {
                        // The price already on the invoice is the floor the user may edit up from.
                        if (d.BaseUnitPrice == 0)
                            d.BaseUnitPrice = d.UnitPrice;
                    }
                    CartItems.AddRange(sale.SaleDetails);
                }

                Sale = sale;
                SelectedCustomer = null;
                SelectedCustomerId = 0;

                // Restore the customer that was saved with the draft — but only when the
                // draft actually carries one. A missing/zero CustomerId must not attach an
                // unrelated customer (which would then compute a membership discount over
                // the restored lines).
                if (sale.CustomerId is > 0)
                {
                    var customer = AllCustomers.FirstOrDefault(c => c.Id == sale.CustomerId.Value);
                    if (customer != null) SelectCustomer(customer);
                }

                // Editing a draft must NOT clear IsDraft: the cart is still a held sale
                // until it is actually converted. IsDraft only becomes 0 in
                // OpenPaymentModal (invoice) or on the server when a booking is created,
                // so an abandoned edit stays in the Draft list instead of turning into
                // an unpaid invoice.
                notificationService.Notify(NotificationSeverity.Info, "Editing",
                    invoice.IsDraft == true
                        ? $"Draft {(string.IsNullOrWhiteSpace(sale.InvoiceNo) ? "#" + sale.SaleMasterId : sale.InvoiceNo)} loaded for editing"
                        : $"Invoice {sale.InvoiceNo} loaded for editing", 3000);
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load Failed",
                    $"Error loading invoice: {ex.Message}", 4000);
            }
        }

        // ── Barcode Scanning ──
        protected async Task OnBarcodeKeyPress(KeyboardEventArgs e)
        {
            if (e.Key == "Enter" && !string.IsNullOrWhiteSpace(BarcodeInput))
            {
                await AddItemByBarcode(BarcodeInput.Trim());
            }
        }

        protected async Task AddItemByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                notificationService.Notify(NotificationSeverity.Warning, "Scan Barcode",
                    "Please scan or type a barcode first.", 3000);
                return;
            }

            if (SelectedEmployeeId <= 0)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Salesman Required",
                    "Please select a salesman before adding items.", 3000);
                return;
            }

            try
            {
                if (Sale.StoreId == null || Sale.StoreId <= 0)
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Store Required",
                        "No store is assigned to your profile. Please contact an administrator.", 4000);
                    return;
                }

                var product = await _serviceUnitOfWork.SaleService.SearchByBarcode(barcode, Sale.StoreId, EditingDraftSaleMasterId);
                if (product == null || product.ItemId == 0 || product.StockQuantity == 0)
                {
                    var storeName = Stores.FirstOrDefault(s => s.Id == Sale.StoreId)?.Name ?? "current store";
                    var confirmed = await dialogService.Confirm(
                        $"Barcode '{barcode}' not found in {storeName}. Do you want to search in other stores?",
                        "Not Found",
                        new ConfirmOptions { OkButtonText = "Yes", CancelButtonText = "No" });

                    if (confirmed == true)
                    {
                        await OpenProductSearchWithTerm(barcode);
                    }
                    return;
                }

                // The barcode lookup is always scoped to the current sale's branch,
                // so a product without an explicit store belongs to that branch.
                product.StoreId ??= Sale.StoreId;

                // A ReturnRefNo / barcode can resolve to a branch other than the cashier's
                // when their own branch does not stock it. Tell them where the stock came
                // from; the line is then added as a booking from that branch (same as the
                // "search in other stores" flow).
                if (product.IsOtherStore && !string.IsNullOrWhiteSpace(product.StoreName))
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Other Branch",
                        $"'{product.ProductName ?? product.Barcode}' is not stocked in your branch. " +
                        $"Loaded with {product.StoreName} stock and will be added as a booking from {product.StoreName}.",
                        6000);
                }

                var available = product.AvailableQuantity ?? product.StockQuantity;
                if (available <= 0)
                {
                    var storeName = Stores.FirstOrDefault(s => s.Id == product.StoreId)?.Name ?? "this branch";
                    notificationService.Notify(NotificationSeverity.Warning, "No Saleable Balance",
                        $"'{product.ProductName ?? product.Barcode}' has no saleable balance in {storeName}. Physical {product.StockQuantity:N2}, booked {product.BookedQty:N2}, draft {product.DraftQty:N2}, in transit {product.OnHoldQty:N2}.",
                        6000);
                    return;
                }

                SearchedProduct = product;
                await PromptQuantityAndAdd(product);
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Scan Failed",
                    $"Error scanning barcode: {ex.Message}", 4000);
            }
            finally
            {
                BarcodeInput = "";
                StateHasChanged();
            }
        }

        // Opens a popup showing the item name, stock quantity and a quantity input
        // (defaults to 1), then adds the chosen quantity to the cart.
        protected async Task PromptQuantityAndAdd(ProductSearchDTO product)
        {
            // Refuse before asking for a quantity: a cart is locked to the branch of
            // its first item, so there is no point walking the cashier through the
            // quantity dialog for an item that cannot be added.
            if (RejectDifferentBranch(product))
                return;

            var showAvg = IsBhuiyaHeadOfficePriceAccess && IsHeadOfficeStore(product.StoreId ?? 0);
            var priceFloor = showAvg && (product.AvgPurchasePrice > 0)
                ? product.AvgPurchasePrice
                : product.UnitPrice;

            var result = await dialogService.OpenAsync<ItemQuantityDialog>("Item Quantity",
                new Dictionary<string, object>
                {
                    { "Product", product },
                    { "ExistingQty", ExistingCartQty(product) },
                    { "ShowAvgPurchasePrice", showAvg },
                    { "PriceFloor", priceFloor }
                },
                new DialogOptions { Width = "420px", AutoFocusFirstElement = false });

            if (result is ItemQuantityDialog.ItemQuantityDialogResult selected && selected.Qty > 0)
            {
                await AddProductToCart(product, selected.Qty, selected.UnitPrice);
                if (CartGrid != null)
                    await CartGrid.Reload();
                StateHasChanged();
            }
        }

        private decimal ExistingCartQty(ProductSearchDTO product)
        {
            return CartItems
                .Where(c => c.ItemId == product.ItemId && c.StoreId == product.StoreId)
                .Sum(c => c.Qty);
        }

        // Branch the cart is locked to: the store of its first line. Once a BANDARTILA
        // item is in the cart, only BANDARTILA items can be added; the lock only changes
        // when the cart is emptied.
        protected int? CartStoreId => CartItems.FirstOrDefault()?.StoreId;

        // True (and notifies the cashier) when the product belongs to a different
        // branch than the one the cart is already locked to.
        private bool RejectDifferentBranch(ProductSearchDTO product)
        {
            if (CartItems.Count == 0 || product.StoreId is null)
                return false;

            var cartStoreId = CartStoreId;
            if (cartStoreId is null || cartStoreId.Value == product.StoreId.Value)
                return false;

            var cartStoreName = GetStoreName(cartStoreId);
            var productStoreName = string.IsNullOrWhiteSpace(product.StoreName)
                ? GetStoreName(product.StoreId)
                : product.StoreName!;
            var itemName = product.ProductName ?? product.ItemName ?? product.Barcode ?? "This item";

            notificationService.Notify(NotificationSeverity.Error, "Different Branch",
                $"'{itemName}' is stocked in {productStoreName}. The cart is already locked to {cartStoreName} — " +
                $"remove the {cartStoreName} items (or clear the cart) before selling an item from another branch.",
                6000);
            return true;
        }

        protected async Task AddProductToCart(ProductSearchDTO product, decimal qty, decimal? unitPrice = null)
        {
            if (!EnsureCounterAssigned())
                return;

            // Final guard for every caller (barcode, product search, dialog): the cart
            // is single-branch, so an item from another branch is refused outright.
            if (RejectDifferentBranch(product))
                return;

            // Whole-unit items (everything except Yards / Meter) cannot take a fractional
            // quantity: snap it to a whole number before the cart ever sees it.
            if (UomRules.Normalize(product.UomName, ref qty))
            {
                notificationService.Notify(NotificationSeverity.Warning, "Whole Units Only",
                    $"{product.UomName ?? "This unit"} does not allow decimals. Quantity rounded to {qty:N0}.", 3000);
            }
            if (qty <= 0)
                return;

            var existing = CartItems.FirstOrDefault(c =>
                c.ItemId == product.ItemId && c.StoreId == product.StoreId);

            var inCartQty = existing?.Qty ?? 0;
            var sellableBalance = product.AvailableQuantity ?? product.StockQuantity;
            if (inCartQty + qty > sellableBalance)
            {
                var remaining = sellableBalance - inCartQty;
                var storeName = GetStoreName(product.StoreId);
                var detail = product.AvailableQuantity.HasValue
                    ? $" Physical {product.StockQuantity:N2}, booked {product.BookedQty:N2}, draft {product.DraftQty:N2}, in transit {product.OnHoldQty:N2}."
                    : string.Empty;
                notificationService.Notify(NotificationSeverity.Error, "Insufficient Balance",
                    remaining > 0
                        ? $"Only {remaining:N2} more can be sold in {storeName}. You already have {inCartQty:N2} in the cart.{detail}"
                        : $"No saleable balance remaining in {storeName}. You already have {inCartQty:N2} in the cart.{detail}",
                    6000);
                return;
            }

            // VAT comes from the item's group (Items.GroupId -> Groups.VAT).
            // The API returns null when the item has no group or no VAT is set,
            // in which case the cart shows 0.
            var vat = await _serviceUnitOfWork.SaleService.GetItemVat(product.ItemId) ?? 0m;

            var privileged = IsBhuiyaHeadOfficePriceAccess && IsHeadOfficeStore(product.StoreId ?? 0) && (product.AvgPurchasePrice > 0);

            if (existing != null)
            {
                existing.Qty += qty;
                existing.Vat = vat;
                if (unitPrice.HasValue && (
                        (privileged && unitPrice.Value >= product.AvgPurchasePrice) ||
                        (unitPrice.Value > existing.BaseUnitPrice)))
                    existing.UnitPrice = unitPrice.Value;
                existing.TotalAmount = CalculateLineTotal(existing);
            }
            else
            {
                var detail = SaleDetailDTO.FromProductSearch(product, qty);
                detail.Vat = vat;
                if (unitPrice.HasValue && (
                        (privileged && unitPrice.Value >= product.AvgPurchasePrice) ||
                        (unitPrice.Value > detail.BaseUnitPrice)))
                {
                    detail.UnitPrice = unitPrice.Value;
                }
                detail.TotalAmount = CalculateLineTotal(detail);
                // Capture the salesman selected at the time this row is added, so a
                // single sale can contain lines attributed to different salesmen.
                detail.SalesPersonId = SelectedEmployeeId > 0 ? SelectedEmployeeId : null;
                detail.SalesPersonName = SelectedEmployeeName;
                CartItems.Add(detail);
            }

            DistributeCustomerDiscount();
        }

        // Line total = qty x unit price, plus that line's group VAT (%) when it has one.
        // VAT is per item (Groups.VAT), so a null/zero VAT leaves the total as qty x price.
        // SubTotal is the sum of these totals, so VAT flows into discounts and net payable.
        protected static decimal CalculateLineTotal(SaleDetailDTO item)
            => CalculateLineTotal(item.Qty, item.UnitPrice, item.Vat);

        protected static decimal CalculateLineTotal(decimal qty, decimal unitPrice, decimal? vat)
            => Math.Round(qty * unitPrice + CalculateLineVat(qty, unitPrice, vat), 2);

        // The VAT portion of a line, using the same base (qty x price) and rounding as
        // CalculateLineTotal so the summary always matches the folded-in total.
        protected static decimal CalculateLineVat(decimal qty, decimal unitPrice, decimal? vat)
        {
            if (!vat.HasValue || vat.Value <= 0)
                return 0m;

            return Math.Round(qty * unitPrice * vat.Value / 100m, 2);
        }

        protected string GetStoreName(int? storeId)
        {
            if (storeId == null) return "N/A";
            return Stores.FirstOrDefault(s => s.Id == storeId)?.Name ?? storeId.ToString();
        }

        // ── Search Product Modal ──
        protected async Task OpenProductSearch()
        {
            var parameters = new Dictionary<string, object>
            {
                { "StoreId", Sale.StoreId ?? 0 }
            };
            if (EditingDraftSaleMasterId.HasValue)
                parameters["ExcludeDraftSaleMasterId"] = EditingDraftSaleMasterId.Value;

            var product = await dialogService.OpenAsync<ProductSearchDialog>("Product Search",
                parameters,
                new DialogOptions { Width = "1000px", Height = "700px" });
            if (product is ProductSearchDTO selected && selected.ItemId > 0)
            {
                await PromptQuantityAndAdd(selected);
            }
        }

        protected async Task OpenProductSearchWithTerm(string term)
        {
            var parameters = new Dictionary<string, object>
            {
                { "Barcode", term },
                { "StoreId", Sale.StoreId ?? 0 }
            };
            if (EditingDraftSaleMasterId.HasValue)
                parameters["ExcludeDraftSaleMasterId"] = EditingDraftSaleMasterId.Value;

            var product = await dialogService.OpenAsync<ProductSearchDialog>("Product Search",
                parameters,
                new DialogOptions { Width = "700px", Height = "550px" });
            if (product is ProductSearchDTO selected && selected.ItemId > 0)
            {
                await PromptQuantityAndAdd(selected);
            }
        }

        // ── Cart Operations ──
        protected void UpdateCartItemQuantity(SaleDetailDTO item, decimal newQty)
        {
            // Yards / Meter keep their decimals; every other unit is rounded to a whole number.
            if (UomRules.Normalize(item.UomName, ref newQty) && newQty > 0)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Whole Units Only",
                    $"{item.UomName ?? "This unit"} does not allow decimals. Quantity rounded to {newQty:N0}.", 3000);
            }

            if (newQty <= 0)
            {
                CartItems.Remove(item);
            }
            else
            {
                item.Qty = newQty;
                item.TotalAmount = CalculateLineTotal(item);
            }
            SyncInvoiceDiscountFromLines();
            DistributeCustomerDiscount();
            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        // The sale price may be raised in the cart, but never reduced below the
        // originally loaded price (BaseUnitPrice).
        protected void UpdateCartItemPrice(SaleDetailDTO item, decimal newPrice)
        {
            var privileged = IsBhuiyaHeadOfficePriceAccess && IsHeadOfficeStore(item.StoreId ?? 0) && (item.AvgPurchasePrice > 0);
            var floor = privileged ? item.AvgPurchasePrice : item.BaseUnitPrice;
            if (newPrice < floor)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Price Restriction",
                    $"Sale price cannot be set below the allowed price ({floor:N2}).", 3000);
                item.UnitPrice = floor;
            }
            else
            {
                item.UnitPrice = newPrice;
            }
            item.TotalAmount = CalculateLineTotal(item);
            DistributeCustomerDiscount();
            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        // Called when the user manually edits a line's discount (only when equal
        // distribution is OFF). Line.Discount is an allocation of the bill-level
        // invoice discount, so TotalAmount stays gross — the invoice discount is
        // subtracted once in the billing summary.
        protected void UpdateCartItemDiscount(SaleDetailDTO item, decimal? newDiscount)
        {
            // Manual entry is only available when equal distribution is off and
            // the line is not already carrying a campaign/product discount.
            if (DistributeInvoiceDiscountEqually || item.HasDiscount) return;

            var lineGross = Math.Max(item.Qty * item.UnitPrice, 0);
            var discount = Math.Clamp(newDiscount ?? 0, 0, lineGross);

            // A manually entered discount is money: always a whole taka, rounded up.
            item.Discount = CeilDiscount(discount);

            // The manual per-item entries are the source of truth in this mode:
            // keep the bill-level invoice discount in sync with their total so the
            // payable always matches what the cashier typed on the lines.
            SyncInvoiceDiscountFromLines();

            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        // Recomputes the bill-level invoice discount as the sum of the manually
        // entered per-item discounts (flat amount) while equal distribution is off.
        protected void SyncInvoiceDiscountFromLines()
        {
            if (DistributeInvoiceDiscountEqually) return;

            Sale.InvoiceDiscountType = "Flat";
            Sale.InvoiceDiscount = CartItems
                .Where(i => !i.HasDiscount)
                .Sum(i => i.Discount ?? 0);
        }

        // Checkbox handler: switching ON re-runs the equal distribution; switching
        // OFF makes the existing per-item values authoritative for the bill total.
        protected void OnDistributeInvoiceDiscountModeChanged()
        {
            if (DistributeInvoiceDiscountEqually)
            {
                DistributeInvoiceDiscount();
                return;
            }

            SyncInvoiceDiscountFromLines();
            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        protected void RemoveCartItem(SaleDetailDTO item)
        {
            CartItems.Remove(item);
            SyncInvoiceDiscountFromLines();
            DistributeCustomerDiscount();
            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        protected void ClearCart()
        {
            CartItems.Clear();
            SearchedProduct = null;
            SelectedCustomer = null;
            SelectedCustomerId = 0;
            SelectedEmployeeId = 0;
            SelectedEmployeeName = null;
            Sale.InvoiceDiscount = null;
            Sale.CampaignDiscount = null;
            Sale.VatPercentage = 0;
            Sale.ExchangeAmount = null;
            Sale.ReturnInvoiceNo = null;
            Sale.ReturnedItems = new();
            Sale.IsReturnExchange = false;
            _exchangeInvoiceCustomerId = 0;
            _exchangeInvoiceCustomerName = null;
            _exchangeInvoiceNo = null;
            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        // ── Discount Distribution ──
        protected void DistributeInvoiceDiscount()
        {
            if (!CartItems.Any()) return;

            // Only distribute across items that don't already have a product-level discount.
            // Zero-value lines (e.g. a free shopping bag) are excluded: the invoice
            // discount is a percentage of the priced goods and must never make a 0.00
            // line go negative.
            var eligible = CartItems
                .Where(i => !i.HasDiscount && i.UnitPrice * i.Qty > 0)
                .ToList();
            if (!eligible.Any()) return;

            // When distribution is OFF, don't auto-distribute — leave the manually
            // entered per-item discounts alone (including when the invoice discount
            // amount is zero).
            if (!DistributeInvoiceDiscountEqually)
            {
                if (CartGrid != null)
                    CartGrid.Reload();
                StateHasChanged();
                return;
            }

            // Whole-taka discount total, then whole-taka shares.
            decimal totalDiscountAmount = InvoiceDiscountAmount;

            if (totalDiscountAmount <= 0)
            {
                foreach (var item in eligible) item.Discount = 0;
                if (CartGrid != null)
                    CartGrid.Reload();
                StateHasChanged();
                return;
            }

            // Divide the discount across eligible items in whole taka, rounded up
            // per share but never past the total (the last item takes the rest).
            var share = Math.Ceiling(totalDiscountAmount / eligible.Count);
            var remaining = totalDiscountAmount;

            for (int i = 0; i < eligible.Count; i++)
            {
                var item = eligible[i];
                if (i == eligible.Count - 1)
                {
                    item.Discount = Math.Max(remaining, 0);
                }
                else
                {
                    item.Discount = Math.Min(share, remaining);
                    remaining -= item.Discount ?? 0;
                }
            }

            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        protected async Task LoadCustomers()
        {
            try
            {
                var all = await _serviceUnitOfWork.CustomerDetailsService.GetAllCustomers();
                AllCustomers = all.ToList();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load Failed",
                    $"Error loading customers: {ex.Message}", 4000);
            }
        }

        protected async Task LoadEmployeesByStore()
        {
            try
            {
                var storeId = Sale.StoreId ?? 0;
                if (storeId > 0)
                {
                    var employees = await _serviceUnitOfWork.EmployeeService.GetEmployeesByStoreId(storeId);
                    Employees = employees.Where(e => e.Status == 1 && !e.LockoutEnabled).ToList();
                }
                else
                {
                    var employees = await _serviceUnitOfWork.EmployeeService.GetEmployees();
                    Employees = employees.Where(e => e.Status == 1 && !e.LockoutEnabled).ToList();
                }
                SelectedEmployeeId = 0;
                SelectedEmployeeName = null;
                StateHasChanged();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Load Failed",
                    $"Error loading employees: {ex.Message}", 4000);
            }
        }

        protected void SelectCustomerById(int customerId)
        {
            if (customerId <= 0)
            {
                ClearCustomer();
                return;
            }
            var customer = AllCustomers.FirstOrDefault(c => c.Id == customerId);
            if (customer != null) SelectCustomer(customer);
        }

        protected void SelectCustomer(CustomerDetailsDTO customer)
        {
            SelectedCustomer = customer;
            SelectedCustomerId = customer.Id;
            Sale.CustomerId = customer.Id;
            Sale.CustomerName = customer.Name;
            Sale.CustomerPhone = customer.Phone;
            Sale.CustomerAddress = customer.Address;
            Sale.MembershipTypeId = customer.MemberTypeId;
            var discountRate = GetCustomerDiscountRate(customer);
            Sale.DiscountRate = (int)discountRate;
            Sale.MembershipDiscount = MembershipDiscountAmount;
            DistributeCustomerDiscount();
            StateHasChanged();
        }

        protected void ClearCustomer()
        {
            SelectedCustomer = null;
            SelectedCustomerId = 0;
            Sale.CustomerId = null;
            Sale.CustomerName = null;
            Sale.CustomerPhone = null;
            Sale.CustomerAddress = null;
            Sale.MembershipTypeId = null;
            Sale.DiscountRate = null;
            Sale.MembershipDiscount = null;

            // Remove the customer-discount shares from cart items, then restore the
            // invoice-discount allocation. In manual mode the per-item entries are
            // left untouched.
            if (DistributeInvoiceDiscountEqually)
            {
                DistributeInvoiceDiscount();
            }
            else
            {
                if (CartGrid != null)
                    CartGrid.Reload();
                StateHasChanged();
            }
        }

        // ── Customer / Membership Discount Distribution ──
        // The customer's discount is equally divided across cart items that do not
        // already have their own (product-level) discount.
        // Resolves the discount rate from the customer's DTO, falling back to the
        // MembershipType table (looked up by MemberTypeId) when the DTO value is missing.
        protected decimal GetCustomerDiscountRate(CustomerDetailsDTO customer)
        {
            if (customer?.DiscountRate.HasValue == true && customer.DiscountRate.Value > 0)
                return customer.DiscountRate.Value;

            if (customer?.MemberTypeId.HasValue == true)
            {
                var membership = MembershipTypes.FirstOrDefault(m => m.Id == customer.MemberTypeId.Value);
                if (membership?.DiscountRate.HasValue == true && membership.DiscountRate.Value > 0)
                    return membership.DiscountRate.Value;
            }
            return 0;
        }

        protected void DistributeCustomerDiscount()
        {
            if (!CartItems.Any() || SelectedCustomer == null)
            {
                return;
            }

            var discountRate = GetCustomerDiscountRate(SelectedCustomer);
            if (discountRate <= 0)
            {
                return;
            }

            // Manual per-item discount entry is active. Membership shares and manual
            // allocations use the same line Discount field, so don't overwrite them.
            if (!DistributeInvoiceDiscountEqually)
            {
                return;
            }

            // Only distribute across items that don't already have a product-level discount.
            // Zero-value lines are excluded for the same reason as the invoice discount.
            var eligible = CartItems
                .Where(i => !i.HasDiscount && i.UnitPrice * i.Qty > 0)
                .ToList();
            if (!eligible.Any()) return;

            // Whole-taka membership discount total, then whole-taka shares.
            decimal totalDiscountAmount = MembershipDiscountAmount;
            if (totalDiscountAmount <= 0)
            {
                foreach (var item in eligible) item.Discount = 0;
                if (CartGrid != null)
                    CartGrid.Reload();
                StateHasChanged();
                return;
            }

            // Divide the discount across eligible items in whole taka, rounded up
            // per share but never past the total (the last item takes the rest).
            var share = Math.Ceiling(totalDiscountAmount / eligible.Count);
            var remaining = totalDiscountAmount;

            for (int i = 0; i < eligible.Count; i++)
            {
                var item = eligible[i];
                if (i == eligible.Count - 1)
                {
                    item.Discount = Math.Max(remaining, 0);
                }
                else
                {
                    item.Discount = Math.Min(share, remaining);
                    remaining -= item.Discount ?? 0;
                }
            }

            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        // ── Employee Selection ──
        protected void OnEmployeeChanged(int employeeId)
        {
            SelectedEmployeeId = employeeId;
            var emp = Employees.FirstOrDefault(e => e.Id == employeeId);
            SelectedEmployeeName = emp?.Name;

            // Each cart row keeps the salesman it was added with, so a single sale
            // can contain lines attributed to different salesmen. Do NOT overwrite
            // the existing rows when the dropdown changes.
            if (CartGrid != null)
                CartGrid.Reload();
            StateHasChanged();
        }

        // ── Customer Search ──
        protected void OnCustomerSearchInput(ChangeEventArgs args)
        {
            CustomerSearchText = args.Value?.ToString() ?? "";
        }

        protected async Task OnCustomerSearchKeyDown(KeyboardEventArgs e)
        {
            if (e.Key != "Enter") return;

            var searchText = CustomerSearchText?.Trim() ?? "";
            if (string.IsNullOrEmpty(searchText)) return;

            var matches = AllCustomers.Where(c =>
                (!string.IsNullOrEmpty(c.Name) && c.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(c.Phone) && c.Phone.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            if (matches.Count == 1)
            {
                SelectSearchedCustomer(matches[0]);
            }
            else if (matches.Count == 0)
            {
                await OpenAddCustomerModal(searchText);
            }
        }

        protected void SelectSearchedCustomer(CustomerDetailsDTO customer)
        {
            SelectedCustomerId = customer.Id;
            SelectCustomer(customer);
            CustomerSearchText = "";
        }

        protected async Task OpenAddCustomerFromSidebar()
        {
            var text = CustomerSearchText?.Trim();
            await OpenAddCustomerModal(string.IsNullOrWhiteSpace(text) ? null : text);
        }

        protected async Task OpenAddCustomerModal(string? preFilledPhone = null)
        {
            var userId = await GetLocalStorageInt("UserId");
            var parameters = new Dictionary<string, object> { { "CurrentUserId", userId } };
            if (!string.IsNullOrEmpty(preFilledPhone))
                parameters.Add("PreFilledPhone", preFilledPhone);

            var customer = await dialogService.OpenAsync<AddCustomerDialog>("New Customer", parameters);
            if (customer is CustomerDetailsDTO saved && saved.Id > 0)
            {
                notificationService.Notify(NotificationSeverity.Success, "Customer Saved",
                    "Customer created successfully", 3000);
                if (AllCustomers.All(c => c.Id != saved.Id))
                    AllCustomers.Add(saved);
                SelectCustomer(saved);
            }
        }

        // ── Return / Exchange Modal ──
        protected async Task OpenReturnExchangeModal()
        {
            int storeId = Sale.StoreId ?? 0;
            int userId = await GetLocalStorageInt("UserId");

            var result = await dialogService.OpenAsync<ReturnExchangeDialog>("Return / Exchange",
                new Dictionary<string, object>
                {
                    { "StoreId", storeId },
                    { "UserId", userId },
                    { "BillingTotal", BillingTotalBeforeExchange },
                    { "CartCustomerId", SelectedCustomerId },
                    { "CartCustomerName", SelectedCustomer?.Name ?? string.Empty }
                },
                new DialogOptions { Width = "760px" });

            if (result is ExchangeApplyResult exchange)
            {
                // Apply the exchange credit to the current cart; the amount is
                // deducted from the payable when this invoice is created.
                Sale.ExchangeAmount = exchange.ExchangeAmount;
                Sale.ReturnInvoiceNo = exchange.ReturnInvoiceNo;
                Sale.ReturnedItems = exchange.ReturnedItems;
                Sale.IsReturnExchange = true;
                // Proof of the PIN verification - required by the API to save.
                Sale.ReturnVerificationToken = exchange.VerificationToken;
                _exchangeInvoiceCustomerId = exchange.InvoiceCustomerId;
                _exchangeInvoiceCustomerName = exchange.InvoiceCustomerName;
                _exchangeInvoiceNo = exchange.ReturnInvoiceNo;
                notificationService.Notify(NotificationSeverity.Success, "Exchange Applied",
                    $"Exchange credit of {exchange.ExchangeAmount:N2} applied to this sale", 5000);
                StateHasChanged();
            }
            else if (result is ResponseResult res)
            {
                if (res.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Completed", res.Message, 5000);
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Error, "Failed", res.Message, 5000);
                }

                // Refresh the invoice list so the new return/exchange document is visible.
                await LoadInvoices();
            }
        }

        protected void RemoveAppliedExchange()
        {
            Sale.ExchangeAmount = null;
            Sale.ReturnInvoiceNo = null;
            Sale.ReturnedItems = new();
            Sale.IsReturnExchange = false;
            _exchangeInvoiceCustomerId = 0;
            _exchangeInvoiceCustomerName = null;
            _exchangeInvoiceNo = null;
            StateHasChanged();
        }

        // ── Payment Modal ──
        protected async Task OpenPaymentModal()
        {
            if (!EnsureCounterAssigned())
                return;

            // The invoice discount may not exceed the cap configured on the group of
            // the signed-in user (Group Roles -> Maximum Discount). The server repeats
            // this check on save; this is the user-facing guard.
            if (IsInvoiceDiscountOverLimit)
            {
                await dialogService.Alert(
                    $"Invoice discount of {InvoiceDiscountPercent:N2}% exceeds the maximum allowed discount of {MaxInvoiceDiscountPercent!.Value:N2}% for your group. Please reduce it before finalising.",
                    "Discount Limit Exceeded",
                    new AlertOptions { OkButtonText = "OK" });
                return;
            }

            // Customer is now mandatory for every sale (draft / booking too). The
            // previous conditional checks (discount / cross-store / due) are commented
            // out below and replaced by this single always-on guard.
            if (SelectedCustomer == null)
            {
                await dialogService.Alert(
                    "A customer is required to complete this sale. Please select a customer first.",
                    "Customer Required",
                    new AlertOptions { OkButtonText = "OK" });
                return;
            }

            // ── (commented out) discount-required guard ──
            // if (IsCustomerRequiredForDiscount)
            // {
            //     await dialogService.Alert(
            //         "A discount is applied to this bill, so a customer must be selected before finalising. Please select a customer or remove the discount.",
            //         "Customer Required",
            //         new AlertOptions { OkButtonText = "OK" });
            //     return;
            // }

            // ── (commented out) cross-store guard ──
            // if (IsCrossStoreSale && SelectedCustomer == null)
            // {
            //     await dialogService.Alert(
            //         "This sale contains items from a different store, so a customer must be selected before finalising. Please select a customer.",
            //         "Customer Required",
            //         new AlertOptions { OkButtonText = "OK" });
            //     return;
            // }

            // Can only finalize a sale when every line in the cart belongs to
            // the same store.
            if (CartItems.Select(c => c.StoreId).Distinct().Count() > 1)
            {
                await dialogService.Alert(
                    "You cannot save the sale because all items are not from the same store.",
                    "Same Store Required",
                    new AlertOptions { OkButtonText = "OK" });
                return;
            }

            // Exchange amount may not exceed the billing total of the current cart.
            if ((Sale.ExchangeAmount ?? 0) > BillingTotalBeforeExchange)
            {
                await dialogService.Alert(
                    $"Exchange amount of {(Sale.ExchangeAmount ?? 0):N2} cannot exceed the billing total of {BillingTotalBeforeExchange:N2}. Reduce it or remove the exchange credit before finalising.",
                    "Exchange Amount Too High",
                    new AlertOptions { OkButtonText = "OK" });
                return;
            }

            // The exchange credit was taken from an invoice that belongs to a
            // specific customer. If the cart customer was changed afterwards, the
            // exchange no longer matches and must not be saved.
            if (Sale.IsReturnExchange == true
                && (Sale.ExchangeAmount ?? 0) > 0
                && _exchangeInvoiceCustomerId > 0
                && SelectedCustomerId > 0
                && SelectedCustomerId != _exchangeInvoiceCustomerId)
            {
                await dialogService.Alert(
                    $"The customer in the cart ({SelectedCustomer?.Name}) does not match the customer on the exchange invoice "
                    + $"{_exchangeInvoiceNo} ({_exchangeInvoiceCustomerName}). "
                    + "Please change the customer in the cart back to match the invoice, or remove the exchange credit.",
                    "Customer Mismatch",
                    new AlertOptions { OkButtonText = "OK" });
                return;
            }

            var result = await dialogService.OpenAsync<PaymentDialog>("Payment",
                new Dictionary<string, object>
                {
                    { "NetPayable", NetPayable },
                    { "StoreId", Sale.StoreId },
                    { "CustomerSelected", SelectedCustomer != null },
                    { "IsBooking", IsCrossStoreSale }
                });
            if (result is not PaymentResultDTO paymentResult || paymentResult.Payments.Count == 0)
                return;

            Sale.SubTotal = SubTotal;
            Sale.VatAmount = CalculatedVat;
            Sale.CampaignDiscount = CampaignDiscountAmount > 0 ? CampaignDiscountAmount : null;
            Sale.MembershipDiscount = MembershipDiscountAmount > 0 ? MembershipDiscountAmount : null;
            Sale.TotalDiscount = InvoiceDiscountAmount + CampaignDiscountAmount + MembershipDiscountAmount + PaisaDiscount;
            Sale.NetAmount = NetPayable;
            Sale.PaidAmount = paymentResult.Payments.Sum(p => p.PaidAmount ?? 0);
            Sale.DueAmount = Math.Max(0, Sale.NetAmount - (Sale.PaidAmount ?? 0));
            Sale.PaymentStatus = Sale.DueAmount <= 0 ? "Paid" :
                (Sale.PaidAmount > 0 ? "Partial" : "Due");

            // ── (commented out) due-requires-customer guard ──
            // if (Sale.DueAmount > 0 && SelectedCustomer == null)
            // {
            //     notificationService.Notify(NotificationSeverity.Warning, "Customer Required",
            //         "Customer is mandatory when the invoice has a due. Please select a customer first.", 4500);
            //     return;
            // }

            // Cash tendered / change returned are kept for the printed invoice
            // ("Cash Tendered" / "Balance (returned)"). Only the applied part of
            // each payment is stored in PaymentTransactions, so the GL voucher
            // stays balanced.
            Sale.CashTendered = paymentResult.CashTendered > 0 ? paymentResult.CashTendered : null;
            Sale.BalanceReturned = paymentResult.BalanceReturned > 0 ? paymentResult.BalanceReturned : null;

            Sale.SaleDetails = CartItems.ToList();
            Sale.PaymentTransactions = paymentResult.Payments.ToList();

            // This is the point where a held draft actually becomes a sale: clearing
            // IsDraft lets the server run the paid path (payments, stock out,
            // requisition, booking split) instead of the draft-only path. A draft that
            // is opened for editing and then abandoned therefore stays IsDraft = 1.
            Sale.IsDraft = false;

            var saveResult = await _serviceUnitOfWork.SaleService.SaveSale(Sale);

            if (saveResult.IsSuccessStatus)
            {
                // The server may have overridden the invoice number (BK-… for bookings)
                // and decides IsBooking from the cart items. Sync the client copy so the
                // auto-downloaded PDF prints the right heading and number.
                if (!string.IsNullOrEmpty(saveResult.Id))
                    Sale.InvoiceNo = saveResult.Id;

                // A booking is identified by its BK- invoice number (the server decides
                // the prefix). Derive IsBooking from the number rather than from the
                // dynamic Data payload, which deserialises as a System.Text.Json
                // JsonElement and breaks a plain `!= null` check at runtime.
                Sale.IsBooking = !string.IsNullOrEmpty(Sale.InvoiceNo)
                    && Sale.InvoiceNo.StartsWith("BK-", StringComparison.OrdinalIgnoreCase);

                // A draft is held for later, not issued, so it must never produce a PDF.
                if (Sale.IsDraft == true)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Draft Saved",
                        "Draft saved. No invoice was printed.", 4000);
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Success, "Sale Saved",
                        $"Invoice: {Sale.InvoiceNo}, Amount: {Sale.NetAmount:N2}", 5000);
                    if (paymentResult.BalanceReturned > 0)
                        notificationService.Notify(NotificationSeverity.Info, "Return Change",
                            $"Return {paymentResult.BalanceReturned:N2} to the customer.", 6000);
                    // The server returns the Return/Exchange PIN once, on the save that
                    // completed the payment - it is printed on this slip only.
                    await DownloadPosInvoice(Sale, ReadReturnPin(saveResult.Data));
                }

                // Clear the cart after a successful save and refresh the UI.
                CartItems.Clear();
                StateHasChanged();
                if (CartGrid != null)
                    await CartGrid.Reload();

                if (Sale.IsDraft != true)
                {
                    notificationService.Notify(NotificationSeverity.Info, "Invoice Downloaded",
                        "Invoice downloaded successfully. Cart cleared.", 3500);
                }

                await ResetForNewSale();
            }
            else
            {
                notificationService.Notify(NotificationSeverity.Error, "Error", saveResult.Message, 4000);
            }
        }

        /// <summary>
        /// "Served by" text for the printed invoice. The API resolves the creator's login
        /// name (core_users.UserName) on every read; an invoice printed immediately after
        /// saving has no such read, so fall back to the signed-in user's own name when the
        /// sale was created by them. Never print a raw user id.
        /// </summary>
        protected string ResolveServedBy(SaleMasterDTO sale)
        {
            if (!string.IsNullOrWhiteSpace(sale.CreatedByName))
                return sale.CreatedByName!;

            if (sale.CreatedBy.HasValue && sale.CreatedBy.Value > 0
                && sale.CreatedBy.Value == CurrentUserId
                && !string.IsNullOrWhiteSpace(CurrentUserName))
                return CurrentUserName!;

            return string.Empty;
        }

        // ── POS Invoice PDF ──
        protected async Task DownloadPosInvoice(SaleMasterDTO sale, string? returnPin = null)
        {
            try
            {
                if (sale == null) return;

                // Always print the PERSISTED document, never the in-memory cart copy:
                // the automatic print after save and a reprint from any list then use
                // the same data and produce the same invoice. If the reload fails the
                // passed object is printed instead.
                sale = await ReloadForPrintAsync(sale);

                if (sale.SaleDetails == null || sale.SaleDetails.Count == 0) return;

                // A sale loaded back from the API carries CreatedDate, not SalesDate;
                // fall back to it so the printed invoice shows the sale date rather
                // than the moment the PDF was generated.
                if (sale.SalesDate == default && sale.CreatedDate != default)
                    sale.SalesDate = sale.CreatedDate;

                var store = Stores.FirstOrDefault(s => s.Id == sale.StoreId);

                // Resolve payment method display names (0 = Cash, otherwise the financial
                // account) so the PDF can print the same breakdown shown in the dialog.
                var paymentTypeNames = new Dictionary<int, string> { { 0, "Cash" } };
                try
                {
                    var accounts = await _serviceUnitOfWork.FinancialAccountsService
                        .GetFinancialAccountsForDropdown(sale.StoreId);
                    foreach (var a in accounts ?? new List<FinancialAccountDropdownDTO>())
                    {
                        // Only the GL ledger name (e.g. "bKash-914") - no account number.
                        var name = !string.IsNullOrWhiteSpace(a.LedgerName)
                            ? a.LedgerName
                            : a.AccountName;
                        paymentTypeNames[a.Id] = name;
                    }
                }
                catch { /* fall back to account ids */ }

                var pdfBytes = PosInvoicePdfService.GeneratePosInvoice(
                    sale,
                    companyName: "ASIA FASHION",
                    companyAddress: store?.Address ?? "HOSSAIN PLAZA (1ST FLOOR), BANDARTILA, CHATTOGRAM",
                    companyContact: string.Join(" | ", new[] { store?.Contact, store?.Email }.Where(x => !string.IsNullOrWhiteSpace(x))),
                    companyVat: store?.VAT ?? "",
                    servedBy: ResolveServedBy(sale),
                    terms: store?.TermsOfService ?? "",
                    paymentTypeNames: paymentTypeNames,
                    branchName: store?.Name ?? "",
                    returnPin: returnPin);

                var prefix = (sale.IsBooking == true || (sale.InvoiceNo?.StartsWith("BK-") ?? false)) ? "Booking" : "Invoice";
var fileName = $"{prefix}_{sale.InvoiceNo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                await jsRuntimes.InvokeVoidAsync("downloadFileFromBytes", fileName, "application/pdf", pdfBytes);
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Invoice Failed",
                    $"Failed to generate invoice: {ex.Message}", 4000);
            }
        }

        /// <summary>
        /// Re-reads the sale/booking from the API so every print point (automatic
        /// after save, booking payment/delivery, list reprint) renders the same
        /// persisted document. Falls back to the given object when the read fails.
        /// </summary>
        private async Task<SaleMasterDTO> ReloadForPrintAsync(SaleMasterDTO sale)
        {
            try
            {
                SaleMasterDTO? fresh = null;
                if (sale.SaleMasterId > 0)
                    fresh = await _serviceUnitOfWork.SaleService.GetSaleById(sale.SaleMasterId);

                // A converted booking/draft may have soft-deleted its old SalesMaster
                // row; the invoice number still resolves the live document.
                if (fresh == null && !string.IsNullOrWhiteSpace(sale.InvoiceNo))
                    fresh = await _serviceUnitOfWork.SaleService.GetSaleByInvoiceNo(sale.InvoiceNo);

                if (fresh == null) return sale;

                // Keep the document kind the caller already knows.
                if (sale.IsBooking == true) fresh.IsBooking = true;
                return fresh;
            }
            catch
            {
                return sale;
            }
        }

        /// <summary>
        /// Reads the one-time Return/Exchange PIN the API attaches to the save that
        /// completed the payment (never present on read endpoints).
        /// </summary>
        protected static string? ReadReturnPin(object? data)
        {
            if (data is System.Text.Json.JsonElement element
                && element.ValueKind == System.Text.Json.JsonValueKind.Object
                && element.TryGetProperty("ReturnExchangePin", out var pin)
                && pin.ValueKind == System.Text.Json.JsonValueKind.String)
            {
                return pin.GetString();
            }
            return null;
        }

        /// <summary>
        /// Authorized reprint with the PIN: the API checks the REPRINT_PIN permission,
        /// decrypts the PIN and logs the access. Without it the normal reprint hides
        /// the PIN.
        /// </summary>
        protected async Task ReprintWithPin(SaleSummaryDTO invoice)
        {
            if (invoice == null) return;

            var pin = await _serviceUnitOfWork.SaleService.GetReturnPin(invoice.SaleMasterId);
            if (string.IsNullOrWhiteSpace(pin))
            {
                notificationService.Notify(NotificationSeverity.Warning, "No PIN",
                    "No Return/Exchange PIN is available for this invoice, or you are not allowed to reprint it.", 6000);
                return;
            }

            var sale = await _serviceUnitOfWork.SaleService.GetSaleById(invoice.SaleMasterId);
            if (sale == null) return;
            await DownloadPosInvoice(sale, pin);
        }

        // ── Booking Due Payment Modal ──
        protected async Task OpenBookingPayment(SaleSummaryDTO booking)
        {
            if (booking == null) return;

            try
            {
                var sale = await _serviceUnitOfWork.SaleService.GetSaleById(booking.SaleMasterId);

                // A booking must be tied to a customer (either the one already on the
                // booking or the one currently selected on the POS screen).
                if (sale?.CustomerId == null && SelectedCustomer == null)
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Customer Required",
                        "A customer is required for this booking. Please select a customer first.", 4500);
                    return;
                }
                decimal due = sale?.TotalDue ?? booking.TotalDue;
                if (due <= 0)
                {
                    notificationService.Notify(NotificationSeverity.Info, "No Due",
                        $"Invoice {booking.InvoiceNo} has no pending due", 3000);
                    return;
                }

                // Payments are stored against the booking's own store, which may differ
                // from the signed-in user's store for a system-group user.
                int bookingStoreId = booking.StoreId ?? Sale.StoreId ?? 0;

                var result = await dialogService.OpenAsync<PaymentDialog>("Payment",
                    new Dictionary<string, object>
                    {
                        { "NetPayable", due },
                        { "StoreId", bookingStoreId },
                        { "AllowBookingOption", false },
                        { "ShowDeliveredOption", true },
                        { "IsBooking", true },
                        { "ExistingPayments", sale?.PaymentTransactions ?? new List<PaymentTransactionDTO>() }
                    });

                if (result is PaymentResultDTO paymentResult && paymentResult.Payments.Count > 0)
                {
                    int storeId = bookingStoreId;
                    int userId = await GetLocalStorageInt("UserId");

                    var saveResult = await _serviceUnitOfWork.SaleService.SaveDuePayment(
                        booking.SaleMasterId, storeId, paymentResult.Payments.ToList(), userId, paymentResult.IsDelivered);

                    if (saveResult.IsSuccessStatus)
                    {
                        notificationService.Notify(NotificationSeverity.Success, "Payment Saved",
                            saveResult.Message, 4000);

                        // When the due was cleared and the booking was delivered, the
                        // server returns the new sale id. Reload it so the printed
                        // document is the sale invoice (new INV number, booking
                        // reference and the complete payment history), not the booking.
                        int convertedSaleId = int.TryParse(saveResult.Id, out var parsedSaleId) ? parsedSaleId : 0;
                        SaleMasterDTO? printableSale = sale;
                        if (convertedSaleId > 0)
                        {
                            printableSale = await _serviceUnitOfWork.SaleService.GetSaleById(convertedSaleId) ?? sale;
                        }
                        else if (sale != null)
                        {
                            var existingPaid = sale.PaymentTransactions?.Sum(p => p.PaidAmount ?? 0) ?? 0;
                            sale.PaidAmount = existingPaid + paymentResult.Payments.Sum(p => p.PaidAmount ?? 0);
                            sale.DueAmount = Math.Max(0, sale.NetAmount - (sale.PaidAmount ?? 0));
                            sale.PaymentTransactions = (sale.PaymentTransactions ?? new List<PaymentTransactionDTO>())
                                .Concat(paymentResult.Payments)
                                .ToList();
                        }

                        if (printableSale != null)
                            await DownloadPosInvoice(printableSale);

                        ExpandedInvoiceDetails.Remove(booking.SaleMasterId);
                        await LoadBookings();
                        StateHasChanged();
                    }
                    else
                    {
                        notificationService.Notify(NotificationSeverity.Error, "Error",
                            saveResult.Message, 4000);
                    }
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Payment Failed",
                    $"Error processing payment: {ex.Message}", 4000);
            }
        }

        // ── Deliver Booking (convert fully-paid booking to sale) ──
        protected async Task DeliverBooking(SaleSummaryDTO booking)
        {
            if (booking == null) return;

            var confirmed = await dialogService.Confirm(
                $"Deliver booking {booking.InvoiceNo}? Stock will be issued.",
                "Deliver Booking",
                new ConfirmOptions { OkButtonText = "Yes, Deliver", CancelButtonText = "No" });
            if (confirmed != true) return;

            try
            {
                // Stock is issued from the booking's own store, not the signed-in user's.
                int storeId = booking.StoreId ?? Sale.StoreId ?? 0;
                int userId = await GetLocalStorageInt("UserId");

                var saveResult = await _serviceUnitOfWork.SaleService.SaveDuePayment(
                    booking.SaleMasterId, storeId, new List<PaymentTransactionDTO>(), userId, true);

                if (saveResult.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Delivered",
                        $"Invoice {booking.InvoiceNo} converted to sale.", 4000);

                    // Print the converted sale invoice (with booking reference and the
                    // full advance + final payment history) instead of the booking.
                    int convertedSaleId = int.TryParse(saveResult.Id, out var parsedSaleId) ? parsedSaleId : 0;
                    if (convertedSaleId > 0)
                    {
                        var convertedSale = await _serviceUnitOfWork.SaleService.GetSaleById(convertedSaleId);
                        if (convertedSale != null)
                            await DownloadPosInvoice(convertedSale);
                    }

                    await LoadBookings();
                    StateHasChanged();
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Error, "Error", saveResult.Message, 4000);
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error",
                    $"Error delivering booking: {ex.Message}", 4000);
            }
        }

        // ── Cancel Booking ──
        protected async Task CancelBooking(SaleSummaryDTO booking)
        {
            if (booking == null) return;

            var confirmed = await dialogService.Confirm(
                $"Cancel booking {booking.InvoiceNo}? This will revert all stock, payments and requisitions created for this booking.",
                "Cancel Booking",
                new ConfirmOptions { OkButtonText = "Yes, Cancel", CancelButtonText = "No" });
            if (confirmed != true) return;

            try
            {
                // Reversal applies to the booking's own store, not the signed-in user's.
                int storeId = booking.StoreId ?? Sale.StoreId ?? 0;
                int userId = await GetLocalStorageInt("UserId");

                var result = await _serviceUnitOfWork.SaleService.CancelBooking(
                    booking.SaleMasterId, storeId, userId);

                if (result.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Booking Cancelled",
                        result.Message, 4000);
                    ExpandedInvoiceDetails.Remove(booking.SaleMasterId);
                    await LoadBookings();
                    StateHasChanged();
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Error, "Error",
                        result.Message, 4000);
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Cancel Failed",
                    $"Error cancelling booking: {ex.Message}", 4000);
            }
        }

        // ── Delete Draft ──
        protected async Task DeleteDraft(SaleSummaryDTO draft)
        {
            if (draft == null) return;

            var confirmed = await dialogService.Confirm(
                $"Delete draft {draft.InvoiceNo}? The held items will be discarded and cannot be recovered.",
                "Delete Draft",
                new ConfirmOptions { OkButtonText = "Yes, Delete", CancelButtonText = "No" });
            if (confirmed != true) return;

            try
            {
                var result = await _serviceUnitOfWork.SaleService.DeleteSale(draft.SaleMasterId);

                if (result.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Draft Deleted",
                        result.Message, 4000);
                    ExpandedInvoiceDetails.Remove(draft.SaleMasterId);
                    ExpandedInvoiceLoading.Remove(draft.SaleMasterId);
                    await LoadDrafts();
                    StateHasChanged();
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Error, "Error",
                        result.Message, 4000);
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Delete Failed",
                    $"Error deleting draft: {ex.Message}", 4000);
            }
        }

        // ── Void Invoice ──
        protected async Task VoidInvoice(SaleSummaryDTO invoice)
        {
            if (invoice == null) return;

            var confirmed = await dialogService.Confirm(
                $"Void invoice {invoice.InvoiceNo}? This will revert stock, payments and requisitions created for this invoice.",
                "Void Invoice",
                new ConfirmOptions { OkButtonText = "Yes, Void", CancelButtonText = "No" });
            if (confirmed != true) return;

            try
            {
                int userId = await GetLocalStorageInt("UserId");

                var result = await _serviceUnitOfWork.SaleService.VoidSale(invoice.SaleMasterId, userId > 0 ? userId : null);

                if (result.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Invoice Voided",
                        result.Message, 4000);
                    ExpandedInvoiceDetails.Remove(invoice.SaleMasterId);
                    ExpandedInvoiceLoading.Remove(invoice.SaleMasterId);
                    await LoadInvoices();
                    StateHasChanged();
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Error, "Error",
                        result.Message, 4000);
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Void Failed",
                    $"Error voiding invoice: {ex.Message}", 4000);
            }
        }

        // ── Hold Draft ──
        protected async Task HoldAsDraft()
        {
            if (!EnsureCounterAssigned())
                return;

            // Customer is mandatory for drafts too.
            if (SelectedCustomer == null)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Customer Required",
                    "A customer is required to save a draft. Please select a customer first.", 4500);
                return;
            }

            try
            {
                Sale.SubTotal = SubTotal;
                Sale.VatAmount = CalculatedVat;
                Sale.CampaignDiscount = CampaignDiscountAmount > 0 ? CampaignDiscountAmount : null;
                Sale.MembershipDiscount = MembershipDiscountAmount > 0 ? MembershipDiscountAmount : null;
                // The discount breakdown has to be stored with the draft exactly as the
                // pay path does, otherwise the draft row carries a stale TotalDiscount.
                Sale.TotalDiscount = InvoiceDiscountAmount + CampaignDiscountAmount + MembershipDiscountAmount + PaisaDiscount;
                Sale.NetAmount = NetPayable;
                Sale.SaleDetails = CartItems.ToList();
                Sale.IsDraft = true;

                var result = await _serviceUnitOfWork.SaleService.SaveSale(Sale);
                if (result.IsSuccessStatus)
                {
                    // Intentionally no invoice download here: a draft is not an issued sale.
                    // A draft does not consume an invoice number; the number is assigned
                    // when the draft is converted into an invoice or booking.
                    notificationService.Notify(NotificationSeverity.Success, "Draft Saved",
                        "Draft saved. It will receive an invoice number when converted.", 4000);
                    await ResetForNewSale();
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Error, "Error", result.Message, 4000);
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Draft Failed",
                    $"Error saving draft: {ex.Message}", 4000);
            }
        }

        protected async Task ResetForNewSale()
        {
            try
            {
                int? lastStoreId = Sale.StoreId;
                int? lastShiftId = Sale.ShiftId;

                CartItems.Clear();
                SelectedCustomer = null;
                SelectedCustomerId = 0;
                SelectedEmployeeId = 0;
                SelectedEmployeeName = null;
                SearchedProduct = null;
                Sale = _serviceUnitOfWork.SaleService.CreateNew();
                Sale.StoreId = lastStoreId > 0 ? lastStoreId : Stores.FirstOrDefault()?.Id;
                Sale.ShiftId = lastShiftId > 0 ? lastShiftId : Shifts.FirstOrDefault()?.Id;
                Sale.CreatedBy = await GetLocalStorageInt("UserId");
                // The invoice number is assigned server-side when the cart is saved.
                if (CartGrid != null)
                    await CartGrid.Reload();
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Reset Failed",
                    $"Error resetting sale: {ex.Message}", 4000);
            }
            StateHasChanged();
        }

        public void Dispose()
        {
            CartGrid?.Dispose();
            NavigationGuard.IsGuardActive = false;
        }
    }
}
