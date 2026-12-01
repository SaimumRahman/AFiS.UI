using JM.UI.Entities.Model.Colors;
using JM.UI.Entities.Model.InvRequisition;
using JM.UI.Entities.Model.Items;
using JM.UI.Entities.Model.MesurementUnits;
using JM.UI.Entities.Model.Sizes;
using JM.UI.Entities.Model.Stores;
using JM.UI.Entities.Model.Transfer;
using JM.UI.Service.Transfer;
using JM.UI.Service.UnitOfWork;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Radzen;
using Radzen.Blazor;

namespace JM.UI.Client.Pages.Transfers
{
    public partial class ItemTransferEntryComponent : AddEditPageBase
    {
        [Inject]
        public IServiceUnitOfWork _serviceUnitOfWork { get; set; } = default!;
        [Inject] 
        public ITransferService TransferService { get; set; } = default!;
        [Inject] 
        public DialogService dialogService { get; set; } = default!;
        [Inject] ProtectedLocalStorage _localStorage { get; set; }
        [Parameter] 
        public int? Id { get; set; }
        [Parameter]
        public int? RequisitionId { get; set; }
        protected bool IsFromRequisitionMode => RequisitionId.HasValue && RequisitionId.Value > 0;
        protected bool IsFromStoreReadOnly { get; set; } = false;
        protected bool IsDamagedMode { get; set; } = false;
        protected bool IsSystemGroupUser { get; set; } = false;

        /// <summary>
        /// True when the logged-in user's own store is the Head Office. Loading items
        /// from a purchase (SystemInvoiceNo) into the preview grid is restricted to it.
        /// </summary>
        protected bool IsHeadOfficeUser { get; set; } = false;
        protected int CurrentUserId { get; set; } = 0;
        protected TransferMasterDTO Transfer { get; set; } = new();
        protected List<TransferDetailDTO> TransferDetails { get; set; } = new();
        protected TransferDetailDTO CurrentDetail { get; set; } = new();

        protected TransferDetailDTO? _editingItem = null;
        protected List<TransferPreviewRow> PreviewItems { get; set; } = new();
        protected RadzenDataGrid<TransferPreviewRow> PreviewGrid = new();
        protected decimal? SharedIssueQty { get; set; }
        protected string SharedSerialNo { get; set; } = string.Empty;
        protected string SharedCreatedRemarks { get; set; } = string.Empty;

        // ── UoM quantity rules ──────────────────────────────────────────────
        // Yards / Meter (and their spellings) accept decimals; every other unit is
        // whole units only. The shared qty box keeps decimals only while every
        // preview row allows them.
        protected bool SharedQtyAllowsDecimal =>
            !PreviewItems.Any() || PreviewItems.All(r => UomRules.AllowsDecimalQuantity(r.UnitName));

        protected string SharedQtyStep => UomRules.StepFor(SharedQtyAllowsDecimal);
        protected string SharedQtyFormat => UomRules.FormatFor(SharedQtyAllowsDecimal);
        protected IEnumerable<StoreDTO> Stores { get; set; } = new List<StoreDTO>();
        protected IEnumerable<StoreDTO> ToStores { get; set; } = new List<StoreDTO>();
        protected IEnumerable<LookupItemDTO> TransferTypes { get; set; } = new List<LookupItemDTO>();
        protected IEnumerable<ColorsDTO> Colors { get; set; } = new List<ColorsDTO>();
        protected IEnumerable<SizesDTO> Sizes { get; set; } = new List<SizesDTO>();
        protected IEnumerable<MesurementUnitModelDTO> Units { get; set; } = new List<MesurementUnitModelDTO>();
        protected IEnumerable<ItemDTO> AvailableItems { get; set; } = new List<ItemDTO>();

        protected bool IsLoading { get; set; } = false;
        protected bool IsProcessing { get; set; } = false;
        protected bool IsSearchingBarcode { get; set; } = false;
        protected bool IsScanningBarcode { get; set; } = false;
        protected bool DisableItemFields { get; set; } = false;
        protected bool IsEditItemMode { get; set; } = false;
        protected string BarcodeSearchText { get; set; } = string.Empty;

        // â”€â”€ Scan textbox (direct-to-grid, qty = 1) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        protected string ScanBarcodeText { get; set; } = string.Empty;
        protected RadzenTextBox _barcodeInputRef = default!;

        // ── Purchase (SystemInvoiceNo) → preview grid ───────────────────────
        protected string PurchaseInvoiceNo { get; set; } = string.Empty;
        protected bool IsLoadingPurchase { get; set; } = false;
        private bool _shouldFocusBarcodeInput;
        private bool _isFirstRender = true;
        protected bool IsEditMode => Id.HasValue && Id.Value > 0;
        protected string PageTitle => IsEditMode ? "Edit Item Transfer" : IsFromRequisitionMode ? "Transfer from Requisition" : "New Item Transfer";

        protected RadzenDataGrid<TransferDetailDTO> ItemsGrid = default!;


        // â”€â”€ Lifecycle â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        protected override async Task OnInitializedAsync()
        {
            NavigationGuard.IsGuardActive = true;
            await TokenService.InitializeTokenAsync();
            //await LoadLookupData();

            if (IsEditMode)
                await LoadTransfer();
            else
                await InitializeTransfer();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && _isFirstRender)
            {
                _isFirstRender = false;
                await LoadLookupData();
                StateHasChanged();
            }

            if (_shouldFocusBarcodeInput)
            {
                _shouldFocusBarcodeInput = false;
                await _barcodeInputRef.Element.FocusAsync();
            }
        }
        // â”€â”€ Initialization â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        private async Task InitializeTransfer()
        {
            Transfer = TransferService.CreateNewTransfer(companyId: 1, createdBy: 1);
            Transfer.TransferDate = DateTime.Today;
            TransferDetails = new List<TransferDetailDTO>();
            CurrentDetail = TransferService.CreateNewDetailLine();
            PreviewItems = new List<TransferPreviewRow>();

            if (Stores.Any())
            {
                var central = Stores.FirstOrDefault(s =>
                    s.Name.Contains("Central", StringComparison.OrdinalIgnoreCase));
                if (central != null) Transfer.StoreId = central.Id;
            }
        }


        // â”€â”€ Data Loading â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        private async Task LoadLookupData()
        {
            try
            {
                int storeId = await GetLocalStorageInt("StoreId");
                CurrentUserId = await GetLocalStorageInt("UserId");

                // Users in a system group (GroupsRole.IsSystem = 1) may choose any
                // transfer type; everyone else is restricted to Internal Transfer.
                try
                {
                    IsSystemGroupUser = await _serviceUnitOfWork.UserGroupService
                                            .GetSystemGroupCountByUserId(CurrentUserId) > 0;
                }
                catch
                {
                    IsSystemGroupUser = false;
                }

                Console.WriteLine($"[DEBUG] StoreId={storeId}, UserId={CurrentUserId}");

                var stores = await _serviceUnitOfWork.StoreService.GetStores()
                             ?? new List<StoreDTO>();
                Stores = stores;
                ToStores = stores;

                // Loading items from a purchase invoice is a Head Office function. The
                // decision is based on the store the user is logged in with, not on the
                // editable From Store dropdown below.
                var loggedInStore = stores.FirstOrDefault(s => s.Id == storeId);
                IsHeadOfficeUser = loggedInStore != null &&
                                   loggedInStore.Name.Contains("Head Office", StringComparison.OrdinalIgnoreCase);

                if (CurrentUserId == 1)
                {
                    var headOfficeStore = stores.FirstOrDefault(s =>
                        s.Name.Contains("Head Office", StringComparison.OrdinalIgnoreCase));

                    Transfer.StoreId = headOfficeStore?.Id
                                          ?? stores.FirstOrDefault(s => s.Id == storeId)?.Id
                                          ?? 0;
                    IsFromStoreReadOnly = false;
                }
                else
                {
                    var matchedStore = stores.FirstOrDefault(s => s.Id == storeId);

                    if (matchedStore == null)
                    {
                        notificationService.Notify(
                            NotificationSeverity.Warning,
                            "Store Not Found",
                            $"Your assigned store (Id = {storeId}) was not found. Please contact admin.",
                            duration: 7000);
                        Transfer.StoreId = 0;
                    }
                    else
                    {
                        Transfer.StoreId = matchedStore.Id; // âœ… e.g. 1004
                    }

                    IsFromStoreReadOnly = true;
                }

                // â”€â”€ Build To Store list (excludes From Store and Damaged store) â”€â”€
                RebuildToStores();

                // â”€â”€ Load Lookup Lists â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                Colors = await _serviceUnitOfWork.ColorsService.GetColorss()
                          ?? new List<ColorsDTO>();
                Sizes = await _serviceUnitOfWork.SizesService.GetSizess()
                          ?? new List<SizesDTO>();
                Units = await _serviceUnitOfWork.MesurementUnitService.GetMesurementUnits()
                          ?? new List<MesurementUnitModelDTO>();

                // â”€â”€ Load Items based on store type â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                await LoadItemsForStore(Transfer.StoreId);

                // â”€â”€ Transfer Types â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                var transactionTypes = (await _serviceUnitOfWork.TransferTypeService.GetTransferTypes()).ToList();
                TransferTypes = (transactionTypes ?? new List<TransferTypeDTO>())
                    .Select(tt => new LookupItemDTO
                    {
                        Id = tt.TransferTypeId,
                        Name = tt.TransferTypeName
                    }).ToList();

                // Non-system-group users can only perform an Internal Transfer.
                if (!IsSystemGroupUser && !IsEditMode)
                {
                    var internalTransferType = TransferTypes.FirstOrDefault(t =>
                        t.Name.Equals("Internal Transfer", StringComparison.OrdinalIgnoreCase));
                    if (internalTransferType != null)
                        Transfer.TransTypeID = internalTransferType.Id;
                }

                // If coming from requisition, load requisition data
                if (IsFromRequisitionMode)
                    await LoadFromRequisition();
            }
            catch (Exception ex)
            {
                notificationService.Notify(
                    NotificationSeverity.Error,
                    "Error",
                    $"Failed to load lookup data: {ex.Message}");
            }
        }
        private async Task LoadFromRequisition()
        {
            try
            {
                IsLoading = true;

                var requisition = await _serviceUnitOfWork.InvRequisitionService.GetById(RequisitionId!.Value);
                if (requisition == null)
                {
                    notificationService.Notify(NotificationSeverity.Error, "Not Found",
                        $"Requisition #{RequisitionId} could not be found.");
                    NavigationManager.NavigateTo("/InvRequisitionList");
                    return;
                }

                Transfer.RequisitionID = requisition.RequisitionID;
                Transfer.StoreId = requisition.FromStore;
                Transfer.ToStoreId = requisition.ToStore;
                Transfer.Comments = requisition.Remarks;
                Transfer.TransferDate = DateTime.Today;

                PreviewItems = new List<TransferPreviewRow>();

                var storeItems = (await _serviceUnitOfWork.ItemService
                    .GetItemsByStoreId(requisition.FromStore ?? 0))?.ToList() ?? new List<ItemDTO>();
                var itemLookup = new Dictionary<int, ItemDTO>();
                foreach (var i in storeItems)
                {
                    if (!itemLookup.ContainsKey(i.Id))
                        itemLookup[i.Id] = i;
                }

                var zeroStockSkipped = 0;
                foreach (var detail in requisition.Details.Where(d => !d.IsDeleted))
                {
                    var item = itemLookup.GetValueOrDefault(detail.ItemID);
                    if (item == null) continue;

                    if (item.CurrentStock <= 0)
                    {
                        zeroStockSkipped++;
                        continue;
                    }

                    PreviewItems.Add(new TransferPreviewRow
                    {
                        ItemId = item.Id,
                        Barcode = item.Barcode ?? detail.Barcode ?? string.Empty,
                        ItemName = item.Name ?? detail.ItemName ?? string.Empty,
                        ColorId = item.ColorId,
                        ColorName = Colors.FirstOrDefault(c => c.Id == item.ColorId)?.Name ?? string.Empty,
                        SizeId = item.SizeId,
                        SizeName = Sizes.FirstOrDefault(s => s.Id == item.SizeId)?.Name ?? string.Empty,
                        GroupId = item.GroupId,
                        SubGroupId = item.SubGroupId,
                        DesignId = item.DesignId,
                        UnitId = item.MesurementUnitId,
                        UnitName = Units.FirstOrDefault(u => u.Id == item.MesurementUnitId)?.Name ?? string.Empty,
                        IssueQty = detail.Qty,
                        SalePrice = item.SalePrice ?? 0,
                        StockQuantity = item.CurrentStock,
                        IsNewItem = false,
                    });
                }

                // Whole-unit UoMs only take whole quantities (requisition qty may be fractional).
                foreach (var requisitionRow in PreviewItems)
                    NormalizePreviewQuantity(requisitionRow);

                // Auto-select Internal Transfer type and disable switching
                var internalTransfer = TransferTypes.FirstOrDefault(t =>
                    t.Name.Equals("Internal Transfer", StringComparison.OrdinalIgnoreCase));
                if (internalTransfer != null)
                {
                    Transfer.TransTypeID = internalTransfer.Id;
                    OnTransferTypeChanged(internalTransfer.Id);
                }

                if (zeroStockSkipped > 0)
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Zero-Stock Items Hidden",
                        $"{zeroStockSkipped} requisition line(s) have no stock in the selected store and were skipped.",
                        duration: 7000);
                }

                await LoadItemsForStore(Transfer.StoreId);

                PreviewGrid?.Reload();
                StateHasChanged();

                notificationService.Notify(NotificationSeverity.Info, "Requisition Loaded",
                    $"Requisition '{requisition.RequisitionNo}' loaded with {PreviewItems.Count} item(s).");
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error",
                    $"Failed to load requisition: {ex.Message}");
                NavigationManager.NavigateTo("/InvRequisitionList");
            }
            finally
            {
                IsLoading = false;
            }
        }
        // ── Purchase (SystemInvoiceNo) → preview grid ───────────────────────

        protected async Task OnPurchaseInvoiceKeyUp(Microsoft.AspNetCore.Components.Web.KeyboardEventArgs e)
        {
            if (e.Key != "Enter") return;
            await LoadFromPurchaseAsync();
        }

        /// <summary>
        /// Loads every active line of a purchase (found by its SystemInvoiceNo) into the
        /// editable preview grid, applying the same rules as the barcode paths:
        /// lines already in the preview are skipped, lines with no stock in the From
        /// Store are skipped, and whole-unit UoMs are rounded. Each row keeps the
        /// purchased quantity, capped at what is actually in stock, and stays editable.
        /// </summary>
        protected async Task LoadFromPurchaseAsync()
        {
            // Head Office only. The button is hidden elsewhere, but the Enter key and any
            // future call site still go through here.
            if (!IsHeadOfficeUser)
            {
                notificationService.Notify(
                    NotificationSeverity.Warning,
                    "Restricted",
                    "Loading items from a purchase invoice is only available to the Head Office store.",
                    duration: 6000);
                return;
            }

            var invoiceNo = PurchaseInvoiceNo?.Trim();
            if (string.IsNullOrWhiteSpace(invoiceNo)) return;

            if (!Transfer.StoreId.HasValue || Transfer.StoreId.Value == 0)
            {
                notificationService.Notify(
                    NotificationSeverity.Warning,
                    "Store Not Selected",
                    "Please select a 'From Store' before loading a purchase.",
                    duration: 5000);
                return;
            }

            try
            {
                IsLoadingPurchase = true;
                StateHasChanged();

                var storeName = Stores.FirstOrDefault(s => s.Id == Transfer.StoreId)?.Name
                                ?? $"Store #{Transfer.StoreId}";

                var purchase = await _serviceUnitOfWork.PurchaseService
                    .GetPurchaseItemsForTransfer(invoiceNo, Transfer.StoreId.Value);

                if (purchase == null)
                {
                    notificationService.Notify(
                        NotificationSeverity.Warning,
                        "Purchase Not Found",
                        $"No purchase was found with SystemInvoiceNo '{invoiceNo}'.",
                        duration: 6000);
                    return;
                }

                // Stock is checked against the From Store, so call out a mismatch.
                if (purchase.StoreId.HasValue && purchase.StoreId.Value != Transfer.StoreId.Value)
                {
                    notificationService.Notify(
                        NotificationSeverity.Warning,
                        "Different Store",
                        $"Purchase '{invoiceNo}' was booked into '{purchase.StoreName ?? "#" + purchase.StoreId}', " +
                        $"but this transfer is from '{storeName}'. Only lines with stock there are loaded.",
                        duration: 8000);
                }

                int added = 0, duplicate = 0, noStock = 0, rounded = 0;

                foreach (var line in purchase.Items)
                {
                    var barcode = (line.Barcode ?? string.Empty).Trim();

                    // Already in the preview? Same rule as the barcode dropdown.
                    if (!string.IsNullOrEmpty(barcode) && PreviewItems.Any(r => r.Barcode == barcode))
                    {
                        duplicate++;
                        continue;
                    }

                    // No stock in the From Store? Same rule as the barcode dropdown.
                    if (line.CurrentStock <= 0)
                    {
                        noStock++;
                        continue;
                    }

                    // Default to the purchased quantity, capped at available stock.
                    var issueQty = Math.Min(line.PurchaseQuantity, line.CurrentStock);
                    if (issueQty <= 0) issueQty = line.CurrentStock;

                    var row = new TransferPreviewRow
                    {
                        ItemId = line.ItemId,
                        Barcode = barcode,
                        ItemName = line.ItemName ?? string.Empty,
                        ColorId = line.ColorId,
                        ColorName = !string.IsNullOrWhiteSpace(line.ColorName)
                                        ? line.ColorName
                                        : Colors.FirstOrDefault(c => c.Id == line.ColorId)?.Name ?? string.Empty,
                        SizeId = line.SizeId,
                        SizeName = !string.IsNullOrWhiteSpace(line.SizeName)
                                        ? line.SizeName
                                        : Sizes.FirstOrDefault(s => s.Id == line.SizeId)?.Name ?? string.Empty,
                        GroupId = line.GroupId,
                        SubGroupId = line.SubGroupId,
                        DesignId = line.DesignId,
                        UnitId = line.UnitId,
                        UnitName = line.UnitName ?? string.Empty,
                        IsNewItem = line.IsNewItem,
                        IssueQty = issueQty,
                        SerialNo = SharedSerialNo,
                        CreatedRemarks = SharedCreatedRemarks,
                        StockQuantity = line.CurrentStock,
                        SalePrice = line.SalePrice
                    };

                    // Whole-unit UoMs (anything that is not Yards / Meter) take whole numbers only.
                    if (NormalizePreviewQuantity(row)) rounded++;

                    PreviewItems.Add(row);
                    added++;
                }

                PreviewGrid?.Reload();
                StateHasChanged();

                if (added == 0)
                {
                    notificationService.Notify(
                        NotificationSeverity.Warning,
                        "Nothing Loaded",
                        noStock > 0
                            ? $"No lines from purchase '{invoiceNo}' have stock in '{storeName}'."
                            : $"No new lines to load from purchase '{invoiceNo}'.",
                        duration: 7000);
                    return;
                }

                var parts = new List<string> { $"{added} item(s) loaded from purchase '{invoiceNo}'" };
                if (duplicate > 0) parts.Add($"{duplicate} already in preview");
                if (noStock > 0) parts.Add($"{noStock} skipped (no stock in '{storeName}')");

                notificationService.Notify(
                    NotificationSeverity.Success,
                    "Purchase Loaded",
                    string.Join(", ", parts) + (rounded > 0 ? $" · {rounded} qty rounded to whole units" : "") + ".");
            }
            catch (Exception ex)
            {
                notificationService.Notify(
                    NotificationSeverity.Error,
                    "Load Failed",
                    $"An unexpected error occurred while loading the purchase: {ex.Message}",
                    duration: 7000);
            }
            finally
            {
                IsLoadingPurchase = false;
                StateHasChanged();
            }
        }

        protected async Task LoadTransfer()
        {
            try
            {
                IsLoading = true;

                var master = await TransferService.GetTransferById(Id!.Value);

                if (master is null)
                {
                    notificationService.Notify(NotificationSeverity.Error, "Not Found",
                        $"Transfer #{Id} could not be found.");
                    NavigationManager.NavigateTo("/ItemsTransferList");
                    return;
                }

                Transfer = master;
                TransferDetails = master.Details?.ToList() ?? new List<TransferDetailDTO>();

                if (master.StoreId.HasValue)
                    RebuildToStores();

                CurrentDetail = TransferService.CreateNewDetailLine();
                PreviewItems = new List<TransferPreviewRow>();

                notificationService.Notify(NotificationSeverity.Info, "Loaded",
                    $"Transfer {master.TransferNo} loaded for editing.");
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error",
                    $"Failed to load transfer: {ex.Message}");
                NavigationManager.NavigateTo("/TransferList");
            }
            finally
            {
                IsLoading = false;
            }
        }

        protected void OnFromStoreChanged(int? storeId)
        {
            // Branch users cannot change From Store
            if (IsFromStoreReadOnly) return;

            Transfer.StoreId = storeId;
            RebuildToStores();

            if (Transfer.ToStoreId == storeId)
                Transfer.ToStoreId = null;

            _ = LoadItemsForStore(storeId);

            StateHasChanged();
        }

        protected void OnTransferTypeChanged(int? transTypeId)
        {
            if (transTypeId is null) return;

            var selectedType = TransferTypes.FirstOrDefault(t => t.Id == transTypeId.Value);
            if (selectedType is null) return;

            var isDamaged = selectedType.Name.Equals("Damage", StringComparison.OrdinalIgnoreCase);
            IsDamagedMode = isDamaged;

            if (isDamaged)
            {
                var headOffice = Stores.FirstOrDefault(s =>
                    s.Name.Contains("Head Office", StringComparison.OrdinalIgnoreCase));
                var damagedStore = Stores.FirstOrDefault(s =>
                    s.Code?.Equals("dm", StringComparison.OrdinalIgnoreCase) == true);

                if (headOffice != null)
                    Transfer.StoreId = headOffice.Id;

                if (damagedStore != null)
                    Transfer.ToStoreId = damagedStore.Id;

                _ = LoadItemsForStore(Transfer.StoreId);
            }

            RebuildToStores();
            StateHasChanged();
        }

        private StoreDTO? DamagedStore => Stores.FirstOrDefault(s =>
            s.Code?.Equals("dm", StringComparison.OrdinalIgnoreCase) == true);

        // To Store excludes the From Store and the Damaged store (which is only
        // used implicitly by the Damage transfer type).
        private void RebuildToStores()
        {
            var list = Stores.Where(s => s.Id != Transfer.StoreId).ToList();

            var damaged = DamagedStore;
            if (damaged != null && !IsDamagedMode)
                list = list.Where(s => s.Id != damaged.Id).ToList();

            ToStores = list;
        }


        // �"?�"? Shared Fields Changed �+' Propagate to all preview rows �"?�"?�"?�"?�"?

        protected void OnSharedFieldChanged()
        {
            bool roundedAny = false;

            // Whole-unit UoMs: a fractional shared qty is rounded to a whole number.
            if (SharedIssueQty.HasValue)
            {
                var shared = SharedIssueQty.Value;
                if (UomRules.Normalize(SharedQtyAllowsDecimal, ref shared))
                {
                    SharedIssueQty = shared;
                    roundedAny = true;
                }
            }

            foreach (var row in PreviewItems)
            {
                if (SharedIssueQty.HasValue)
                    row.IssueQty = SharedIssueQty.Value;

                if (NormalizePreviewQuantity(row))
                    roundedAny = true;

                row.SerialNo = SharedSerialNo;
                row.CreatedRemarks = SharedCreatedRemarks;
            }

            if (roundedAny)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Quantity Rounded",
                    "Whole units only for this item's UoM — the quantity was rounded to the nearest whole number.", 4500);
            }

            PreviewGrid?.Reload();
            StateHasChanged();
        }

        protected void OnPreviewRowChanged(TransferPreviewRow row)
        {
            if (row != null && NormalizePreviewQuantity(row))
            {
                notificationService.Notify(NotificationSeverity.Warning, "Quantity Rounded",
                    $"'{row.ItemName}' is measured in {UnitNameOf(row.UnitName, row.UnitId)} — whole units only, quantity rounded to {row.IssueQty:0}.", 4500);
            }

            PreviewGrid?.Reload();
            StateHasChanged();
        }

        protected void RemovePreviewRow(TransferPreviewRow row)
        {
            PreviewItems.Remove(row);
            PreviewGrid?.Reload();
            StateHasChanged();
        }


        // â”€â”€ Barcode Dropdown Search â†’ loads preview grid â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        protected async Task OnBarcodeDropdownChanged(object value)
        {
            var barcode = value?.ToString();
            if (string.IsNullOrWhiteSpace(barcode)) return;

            if (!Transfer.StoreId.HasValue || Transfer.StoreId.Value == 0)
            {
                notificationService.Notify(
                    NotificationSeverity.Warning,
                    "Store Not Selected",
                    "Please select a 'From Store' before searching for items.",
                    duration: 5000);

                BarcodeSearchText = string.Empty;
                StateHasChanged();
                return;
            }

            try
            {
                IsSearchingBarcode = true;
                BarcodeSearchText = barcode;

                var storeName = Stores.FirstOrDefault(s => s.Id == Transfer.StoreId)?.Name
                                ?? $"Store #{Transfer.StoreId}";

                List<ItemDTO>? items = null;

                try
                {
                    items = (await _serviceUnitOfWork.TransferService
                                .SearchByBarcodeUptoColor(barcode, Transfer.StoreId.Value)).ToList();
                }
                catch (Exception innerEx) when (
                    innerEx.Message.Contains("does not contain any JSON") ||
                    innerEx.Message.Contains("isFinalBlock") ||
                    innerEx.Message.Contains("Unexpected error") ||
                    innerEx.Message.Contains("JSON"))   
                {
                    items = null;
                }

                //PreviewItems.Clear();
                //PreviewGrid?.Reload();

                if (items != null && items.Any())
                {
                    DisableItemFields = true;

                    foreach (var item in items)
                    {
                        var itemBarcode = item.Barcode ?? barcode;

                        // Skip if this exact barcode already exists in preview
                        if (PreviewItems.Any(r => r.Barcode == itemBarcode))
                        {
                            notificationService.Notify(
                                NotificationSeverity.Info,
                                "Already in Preview",
                                $"'{item.Name}' ({itemBarcode}) is already in the preview list.");
                            continue;
                        }

                        // Skip items that have no available stock in the From Store
                        if (item.CurrentStock <= 0)
                        {
                            notificationService.Notify(
                                NotificationSeverity.Warning,
                                "No Stock",
                                $"'{item.Name}' ({itemBarcode}) has no available stock in '{storeName}'. Skipped.");
                            continue;
                        }

                        PreviewItems.Add(new TransferPreviewRow
                        {
                            ItemId = item.Id,
                            Barcode = itemBarcode,
                            ItemName = item.Name ?? string.Empty,
                            ColorId = item.ColorId,
                            ColorName = Colors.FirstOrDefault(c => c.Id == item.ColorId)?.Name ?? string.Empty,
                            SizeId = item.SizeId,
                            SizeName = Sizes.FirstOrDefault(s => s.Id == item.SizeId)?.Name ?? string.Empty,
                            GroupId = item.GroupId,
                            SubGroupId = item.SubGroupId,
                            DesignId = item.DesignId,
                            UnitId = item.MesurementUnitId,
                            UnitName = Units.FirstOrDefault(u => u.Id == item.MesurementUnitId)?.Name ?? string.Empty,
                            IsNewItem = false,
                            IssueQty = 0,
                            SerialNo = SharedSerialNo,
                            CreatedRemarks = SharedCreatedRemarks,
                            StockQuantity = item.CurrentStock,
                            SalePrice = item.SalePrice.Value
                        });
                    }
                    PreviewGrid?.Reload();

                    notificationService.Notify(
                        NotificationSeverity.Success,
                        "Items Found",
                        $"{items.Count} item(s) loaded from '{storeName}'.");
                }
                else
                {
                    CurrentDetail.Barcode = barcode;
                    DisableItemFields = false;

                    notificationService.Notify(
                        NotificationSeverity.Warning,
                        "Item Not Found",
                        $"Barcode '{barcode}' was not found in '{storeName}'. " +
                        $"Please verify the barcode or select the correct From Store.",
                        duration: 6000);
                }
            }
            catch (Exception ex)
            {
                PreviewItems.Clear();
                PreviewGrid?.Reload();
                DisableItemFields = false;

                notificationService.Notify(
                    NotificationSeverity.Error,
                    "Search Failed",
                    $"An unexpected error occurred while searching: {ex.Message}",
                    duration: 7000);
            }
            finally
            {
                IsSearchingBarcode = false;
                StateHasChanged();
            }
        }


        // â”€â”€ Scan Barcode Textbox â†’ direct add to final list (qty = 1) â”€

        protected async Task OnScanBarcodeKeyUp(Microsoft.AspNetCore.Components.Web.KeyboardEventArgs e)
        {
            if (e.Key != "Enter") return;
            await ProcessScannedBarcode();
        }

        protected void OnScanBarcodeChange(string value)
        {
            ScanBarcodeText = value;
        }

        private TransferPreviewRow BuildPreviewRow(ItemDTO item, string barcode)
            => new()
            {
                ItemId = item.Id,
                Barcode = item.Barcode ?? barcode,
                ItemName = item.Name ?? string.Empty,
                ColorId = item.ColorId,
                ColorName = Colors.FirstOrDefault(c => c.Id == item.ColorId)?.Name ?? string.Empty,
                SizeId = item.SizeId,
                SizeName = Sizes.FirstOrDefault(s => s.Id == item.SizeId)?.Name ?? string.Empty,
                GroupId = item.GroupId,
                SubGroupId = item.SubGroupId,
                DesignId = item.DesignId,
                UnitId = item.MesurementUnitId,
                UnitName = Units.FirstOrDefault(u => u.Id == item.MesurementUnitId)?.Name ?? string.Empty,
                IsNewItem = false,
                IssueQty = SharedIssueQty ?? 1,
                SerialNo = SharedSerialNo,
                CreatedRemarks = SharedCreatedRemarks,
                StockQuantity = item.CurrentStock,
                SalePrice = item.SalePrice ?? 0
            };

        private TransferPreviewRow? FindPreviewRow(string barcode)
            => PreviewItems.FirstOrDefault(r => r.Barcode == barcode);

        // ── UoM quantity normalisation ──────────────────────────────────────
        // A unit that is not measured by length (PCS, KG, ...) only accepts whole
        // units, so any fractional quantity is rounded to the nearest whole number.

        /// <summary>Unit name of a line, falling back to the unit lookup when it is missing.</summary>
        private string UnitNameOf(string? unitName, int? unitId)
            => !string.IsNullOrWhiteSpace(unitName)
                ? unitName
                : Units.FirstOrDefault(u => u.Id == unitId)?.Name ?? string.Empty;

        /// <summary>
        /// Rounds a preview row's quantity to a whole number when its unit does not
        /// allow decimals. Returns true when the value was changed.
        /// </summary>
        private bool NormalizePreviewQuantity(TransferPreviewRow? row)
        {
            if (row == null) return false;

            var qty = row.IssueQty;
            if (!UomRules.Normalize(UnitNameOf(row.UnitName, row.UnitId), ref qty)) return false;

            row.IssueQty = qty;
            return true;
        }

        /// <summary>
        /// Rounds a confirmed detail line's quantity to a whole number when its unit
        /// does not allow decimals. Returns true when the value was changed.
        /// </summary>
        private bool NormalizeDetailQuantity(TransferDetailDTO? detail)
        {
            if (detail == null) return false;

            var qty = detail.IssueQty;
            if (!UomRules.Normalize(UnitNameOf(detail.UnitName, detail.UnitID), ref qty)) return false;

            detail.IssueQty = qty;
            return true;
        }

        protected async Task ProcessScannedBarcode()
        {
            var barcode = ScanBarcodeText?.Trim();
            if (string.IsNullOrWhiteSpace(barcode)) return;

            if (!Transfer.StoreId.HasValue || Transfer.StoreId.Value == 0)
            {
                notificationService.Notify(
                    NotificationSeverity.Warning,
                    "Store Not Selected",
                    "Please select a 'From Store' before scanning items.",
                    duration: 5000);
                ScanBarcodeText = string.Empty;
                _shouldFocusBarcodeInput = true;
                StateHasChanged();
                return;
            }

            try
            {
                IsScanningBarcode = true;
                StateHasChanged();

                var storeName = Stores.FirstOrDefault(s => s.Id == Transfer.StoreId)?.Name
                                ?? $"Store #{Transfer.StoreId}";

                ItemDTO? item = null;
                try
                {
                    item = await _serviceUnitOfWork.TransferService
                               .SearchByBarcodeExact(barcode, Transfer.StoreId.Value);
                }
                catch (Exception innerEx) when (
                    innerEx.Message.Contains("does not contain any JSON") ||
                    innerEx.Message.Contains("isFinalBlock") ||
                    innerEx.Message.Contains("Unexpected error") ||
                    innerEx.Message.Contains("JSON"))
                {
                    item = null;
                }

                if (item == null)
                {
                    notificationService.Notify(
                        NotificationSeverity.Warning,
                        "Item Not Found",
                        $"Barcode '{barcode}' was not found in '{storeName}'.",
                        duration: 5000);
                    ScanBarcodeText = string.Empty;
                    _shouldFocusBarcodeInput = true;
                    StateHasChanged();
                    return;
                }

                var itemBarcode = item.Barcode ?? barcode;
                var issueQty = SharedIssueQty ?? 1;

                // Whole-unit UoMs (anything that is not Yards / Meter) may only take
                // whole quantities, so a fractional entry is rounded once, up front.
                var uomName = Units.FirstOrDefault(u => u.Id == item.MesurementUnitId)?.Name ?? string.Empty;
                if (UomRules.Normalize(uomName, ref issueQty))
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Quantity Rounded",
                        $"'{item.Name}' is measured in {uomName} — whole units only, quantity rounded to {issueQty:0}.", 4500);
                }

                // ✅ Already confirmed in the transfer list?
                var existingConfirmed = TransferDetails.FirstOrDefault(d => d.Barcode == itemBarcode);
                if (existingConfirmed != null)
                {
                    var totalQty = existingConfirmed.IssueQty + issueQty;
                    UomRules.Normalize(UnitNameOf(existingConfirmed.UnitName, existingConfirmed.UnitID), ref totalQty);

                    if (totalQty > item.CurrentStock)
                    {
                        notificationService.Notify(
                            NotificationSeverity.Error,
                            "Insufficient Stock",
                            $"'{item.Name}' ({itemBarcode}): Combined qty ({totalQty:N2}) " +
                            $"exceeds available stock ({item.CurrentStock:N0}). Cannot add.");
                        ScanBarcodeText = string.Empty;
                        _shouldFocusBarcodeInput = true;
                        StateHasChanged();
                        return;
                    }

                    existingConfirmed.IssueQty = totalQty;
                    existingConfirmed.UpdatedAt = DateTime.Now;
                    await ItemsGrid.Reload();

                    notificationService.Notify(
                        NotificationSeverity.Success,
                        "Quantity Updated",
                        $"'{item.Name}' qty updated to {totalQty:N2}.");

                    ScanBarcodeText = string.Empty;
                    IsScanningBarcode = false;
                    _shouldFocusBarcodeInput = true;
                    StateHasChanged();
                    return;
                }

                // ✅ Already in the preview grid?
                var existingPreview = FindPreviewRow(itemBarcode);
                if (existingPreview != null)
                {
                    var newTotal = existingPreview.IssueQty + issueQty;
                    UomRules.Normalize(UnitNameOf(existingPreview.UnitName, existingPreview.UnitId), ref newTotal);

                    if (newTotal > item.CurrentStock)
                    {
                        notificationService.Notify(
                            NotificationSeverity.Error,
                            "Insufficient Stock",
                            $"'{item.Name}' ({itemBarcode}): Qty ({newTotal:N2}) " +
                            $"exceeds available stock ({item.CurrentStock:N0}).");
                        ScanBarcodeText = string.Empty;
                        _shouldFocusBarcodeInput = true;
                        StateHasChanged();
                        return;
                    }

                    existingPreview.IssueQty = newTotal;
                    notificationService.Notify(
                        NotificationSeverity.Success,
                        "Quantity Updated",
                        $"'{item.Name}' preview qty updated to {newTotal:N2}.");
                }
                else
                {
                    // ✅ Fresh add → add to PREVIEW grid (not the confirmed TransferDetails list)
                    if (issueQty > item.CurrentStock)
                    {
                        notificationService.Notify(
                            NotificationSeverity.Error,
                            "Insufficient Stock",
                            $"'{item.Name}': no stock available in '{storeName}'.");
                        ScanBarcodeText = string.Empty;
                        _shouldFocusBarcodeInput = true;
                        StateHasChanged();
                        return;
                    }

                    var row = BuildPreviewRow(item, barcode);
                    row.IsNewItem = true;
                    row.IssueQty = issueQty;

                    PreviewItems.Add(row);

                    notificationService.Notify(
                        NotificationSeverity.Success,
                        "Item Added to Preview",
                        $"'{item.Name}' scanned and added to preview with qty = {issueQty:N2}.");
                }

                PreviewGrid?.Reload();
                StateHasChanged();
            }
            catch (Exception ex)
            {
                notificationService.Notify(
                    NotificationSeverity.Error,
                    "Scan Failed",
                    $"An unexpected error occurred: {ex.Message}",
                    duration: 7000);
            }
            finally
            {
                ScanBarcodeText = string.Empty;
                IsScanningBarcode = false;
                _shouldFocusBarcodeInput = true;
                StateHasChanged();
            }
        }


        // â”€â”€ Add Items to Confirmed Grid (from preview) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        protected async Task AddItemToGrid()
        {
            if (IsEditItemMode)
            {
                await UpdateEditedItem();
                return;
            }

            // Whole-unit UoMs only take whole quantities — apply the rule before the
            // zero-quantity filter so a row rounded down to 0 is skipped.
            foreach (var previewRow in PreviewItems)
                NormalizePreviewQuantity(previewRow);

            var validRows = PreviewItems.Where(r => r.IssueQty > 0).ToList();
            if (!validRows.Any())
            {
                notificationService.Notify(NotificationSeverity.Warning, "No Quantity",
                    "Please enter issue quantity for at least one item.");
                return;
            }

            int addedCount = 0;
            int updatedCount = 0;
            var processedRows = new List<TransferPreviewRow>();
            bool hasStockWarnings = false;

            foreach (var row in validRows)
            {
                // â”€â”€ Stock check (preview qty vs available stock) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                if (row.IssueQty > row.StockQuantity)
                {
                    hasStockWarnings = true;
                    notificationService.Notify(NotificationSeverity.Warning, "Insufficient Stock",
                        $"'{row.ItemName}' ({row.Barcode}): Issue qty ({row.IssueQty:N2}) " +
                        $"exceeds available stock ({row.StockQuantity:N0}). " +
                        "Row kept in preview — lower the qty and try again.");
                    continue;
                }

                // â”€â”€ Duplicate check â€” already in confirmed list â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                var existingLine = TransferDetails.FirstOrDefault(i => i.Barcode == row.Barcode);

                if (existingLine != null)
                {
                    // Ask user
                    bool confirmed = await dialogService.Confirm(
                        $"'{row.ItemName}' ({row.Barcode}) is already in the transfer list " +
                        $"with qty {existingLine.IssueQty:N2}. " +
                        $"Do you want to add {row.IssueQty:N2} more?",
                        "Item Already Added",
                        new ConfirmOptions
                        {
                            OkButtonText = "Yes, Add More",
                            CancelButtonText = "No"
                        }) ?? false;

                    if (!confirmed) continue;   // user said No â€” skip silently

                    var totalQty = existingLine.IssueQty + row.IssueQty;
                    UomRules.Normalize(UnitNameOf(existingLine.UnitName, existingLine.UnitID), ref totalQty);

                    // Stock check against combined qty
                    if (totalQty > row.StockQuantity)
                    {
                        hasStockWarnings = true;
                        notificationService.Notify(NotificationSeverity.Warning, "Insufficient Stock",
                            $"'{row.ItemName}' ({row.Barcode}): Combined qty ({totalQty:N2}) " +
                            $"exceeds available stock ({row.StockQuantity:N0}). " +
                            "Row kept in preview — lower the qty and try again.");
                        continue;
                    }

                    // Update qty in confirmed list
                    existingLine.IssueQty = totalQty;
                    existingLine.UpdatedAt = DateTime.Now;
                    updatedCount++;
                    processedRows.Add(row);
                    continue;
                }

                // â”€â”€ Fresh add â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                var newLine = TransferService.CreateNewDetailLine();

                newLine.TransferID = Transfer.TransferId;
                newLine.ItemID = row.ItemId;
                newLine.Barcode = row.Barcode;
                newLine.ItemName = row.ItemName;
                newLine.ColorId = row.ColorId;
                newLine.ColorName = row.ColorName;
                newLine.SizeId = row.SizeId;
                newLine.SizeName = row.SizeName;
                newLine.GroupId = row.GroupId;
                newLine.SubGroupId = row.SubGroupId;
                newLine.DesignId = row.DesignId;
                newLine.UnitID = row.UnitId ?? 0;
                newLine.UnitName = !string.IsNullOrWhiteSpace(row.UnitName)
                                              ? row.UnitName
                                              : Units.FirstOrDefault(u => u.Id == row.UnitId)?.Name;
                newLine.IssueQty = row.IssueQty;
                newLine.SerialNo = row.SerialNo;
                newLine.CreatedRemarks = row.CreatedRemarks;
                newLine.IsNewItem = row.IsNewItem;
                newLine.CreatedAt = DateTime.Now;
                newLine.SalePrice = row.SalePrice;

                TransferDetails.Add(newLine);
                addedCount++;
                processedRows.Add(row);
            }

            // â”€â”€ Reload confirmed grid â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
            await ItemsGrid.Reload();

            // â”€â”€ Clear preview â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
            foreach (var row in processedRows)
            {
                PreviewItems.Remove(row);
            }
            await PreviewGrid.Reload();

            if (processedRows.Count > 0)
            {
                ResetSharedFields();
                BarcodeSearchText = string.Empty;
                DisableItemFields = false;
                CurrentDetail.ColorId = null;
                CurrentDetail.SizeId = null;
                CurrentDetail.Barcode = null;
            }

            // â”€â”€ Notification â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
            if (processedRows.Count == 0)
            {
                if (!hasStockWarnings)
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Nothing Added",
                        "No items were added. Please fix the validation errors and try again.");
                }
                return;
            }

            var parts = new List<string>();
            if (addedCount > 0) parts.Add($"{addedCount} new item(s) added");
            if (updatedCount > 0) parts.Add($"{updatedCount} existing item(s) updated");

            notificationService.Notify(NotificationSeverity.Success, "Done",
                string.Join(", ", parts) + ".");
        }

        // â”€â”€ Edit Item in Confirmed Grid â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        protected async Task EditItem(TransferDetailDTO item)
        {
            _editingItem = item;
            IsEditItemMode = true;

            PreviewItems.Clear();
            ResetSharedFields();

            PreviewItems.Add(new TransferPreviewRow
            {
                ItemId = item.ItemID,
                ItemName = item.ItemName ?? string.Empty,
                Barcode = item.Barcode ?? string.Empty,
                ColorId = item.ColorId,
                ColorName = item.ColorName ?? string.Empty,
                SizeId = item.SizeId,
                SizeName = item.SizeName ?? string.Empty,
                GroupId = item.GroupId,
                SubGroupId = item.SubGroupId,
                DesignId = item.DesignId,
                UnitId = item.UnitID,
                UnitName = item.UnitName ?? string.Empty,
                IsNewItem = item.IsNewItem,
                IssueQty = item.IssueQty,
                SerialNo = item.SerialNo,
                CreatedRemarks = item.CreatedRemarks,
                StockQuantity = AvailableItems.FirstOrDefault(i => i.Id == item.ItemID)?.CurrentStock ?? 0,
                SalePrice = item.SalePrice
            });

            PreviewGrid?.Reload();

            SharedIssueQty = item.IssueQty;
            SharedSerialNo = item.SerialNo ?? string.Empty;
            SharedCreatedRemarks = item.CreatedRemarks ?? string.Empty;

            CurrentDetail = new TransferDetailDTO
            {
                TransferDetailID = item.TransferDetailID,
                TransferID = item.TransferID,
                ItemID = item.ItemID,
                Barcode = item.Barcode,
                ItemName = item.ItemName,
                GroupId = item.GroupId,
                SubGroupId = item.SubGroupId,
                DesignId = item.DesignId,
                ColorId = item.ColorId,
                ColorName = item.ColorName,
                SizeId = item.SizeId,
                SizeName = item.SizeName,
                UnitID = item.UnitID,
                IssueQty = item.IssueQty,
                SerialNo = item.SerialNo,
                CreatedRemarks = item.CreatedRemarks,
                SalePrice = item.SalePrice
            };

            BarcodeSearchText = item.Barcode ?? string.Empty;
            DisableItemFields = true;

            notificationService.Notify(NotificationSeverity.Info, "Edit Mode",
                $"Editing '{item.ItemName}' â€” make changes then click Update.");

            StateHasChanged();
        }

        protected async Task UpdateEditedItem()
        {
            if (_editingItem == null) return;

            var row = PreviewItems.FirstOrDefault();
            if (row == null)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Nothing to update",
                    "The preview grid is empty.");
                return;
            }

            // Whole-unit UoMs only take whole quantities.
            NormalizePreviewQuantity(row);

            if (row.IssueQty <= 0)
            {
                notificationService.Notify(NotificationSeverity.Error, "Validation",
                    "Issue quantity must be greater than 0.");
                return;
            }

            if (row.StockQuantity > 0 && row.IssueQty > row.StockQuantity)
            {
                notificationService.Notify(NotificationSeverity.Error, "Insufficient Stock",
                    $"'{row.ItemName}' ({row.Barcode}): Issue qty ({row.IssueQty:N2}) " +
                    $"does not match available stock ({row.StockQuantity:N0}).");
                return;
            }

            var idx = TransferDetails.IndexOf(_editingItem);
            var updated = new TransferDetailDTO
            {
                TransferDetailID = _editingItem.TransferDetailID,
                TransferID = _editingItem.TransferID,
                ItemID = row.ItemId,
                Barcode = row.Barcode,
                ItemName = row.ItemName,
                ColorId = row.ColorId,
                ColorName = row.ColorName,
                SizeId = row.SizeId,
                SizeName = row.SizeName,
                GroupId = row.GroupId,
                SubGroupId = row.SubGroupId,
                DesignId = row.DesignId,
                UnitID = row.UnitId ?? _editingItem.UnitID,
                UnitName = !string.IsNullOrWhiteSpace(row.UnitName)
                                       ? row.UnitName
                                       : Units.FirstOrDefault(u => u.Id == row.UnitId)?.Name,
                IssueQty = row.IssueQty,
                SerialNo = row.SerialNo,
                CreatedRemarks = row.CreatedRemarks,
                IsNewItem = row.IsNewItem,
                SalePrice = row.SalePrice,
                UpdatedAt = DateTime.Now
            };

            if (idx >= 0)
                TransferDetails[idx] = updated;
            else
                TransferDetails.Add(updated);

            await ItemsGrid.Reload();
            CancelEditItem();

            notificationService.Notify(NotificationSeverity.Success, "Updated",
                $"'{row.ItemName}' updated successfully.");
        }

        protected void CancelEditItem()
        {
            _editingItem = null;
            IsEditItemMode = false;
            DisableItemFields = false;
            BarcodeSearchText = string.Empty;
            CurrentDetail = TransferService.CreateNewDetailLine();
            PreviewItems.Clear();
            PreviewGrid?.Reload();
            ResetSharedFields();
            StateHasChanged();
        }

        protected async Task DeleteItem(TransferDetailDTO item)
        {
            if (item.TransferDetailID > 0)
            {
                var result = await TransferService.DeleteTransferDetail(item.TransferDetailID, 1);

                if (!result.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Error, "Delete Failed",
                        result.Message ?? "Could not delete the transfer detail.");
                    return;
                }
            }

            TransferDetails.Remove(item);
            ItemsGrid?.Reload();
            notificationService.Notify(NotificationSeverity.Success, "Removed",
                "Item removed from transfer.");
        }


        // â”€â”€ Save Transfer â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        protected async Task SaveTransfer()
        {
            if (!ValidateTransfer()) return;

            // Final guard: no detail line may keep a fractional quantity on a UoM
            // that only accepts whole units.
            foreach (var detail in TransferDetails)
                NormalizeDetailQuantity(detail);

            Transfer.Details = TransferDetails;

            var (isValid, errorMessage) = await TransferService.ValidateTransfer(Transfer);
            if (!isValid)
            {
                notificationService.Notify(NotificationSeverity.Error, "Validation", errorMessage);
                return;
            }

            try
            {
                IsProcessing = true;

                var result = await TransferService.SaveUpdateTransfer(Transfer);

                if (result.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Success",
                        result.Message ?? "Transfer saved successfully.");
                    NavigationManager.NavigateTo("/ItemsTransferList");
                }
                else
                {
                    var message = result.Message ?? "An error occurred while saving the transfer.";

                    // Stock availability is a data problem the user has to fix (lower the
                    // qty), so it gets a blocking dialog instead of a toast that scrolls
                    // away. The API prefixes this message with "Insufficient available stock".
                    if (message.Contains("Insufficient available stock", StringComparison.OrdinalIgnoreCase))
                    {
                        await dialogService.Alert(
                            message,
                            "Save Failed",
                            new AlertOptions { OkButtonText = "Cancel" });
                    }
                    else
                    {
                        notificationService.Notify(NotificationSeverity.Error, "Save Failed", message);
                    }
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error",
                    $"Failed to save transfer: {ex.Message}");
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private bool ValidateTransfer()
        {
            if (!Transfer.StoreId.HasValue || Transfer.StoreId.Value == 0)
            {
                notificationService.Notify(NotificationSeverity.Error, "Validation",
                    "Please select the From Store.");
                return false;
            }
            if (!Transfer.ToStoreId.HasValue || Transfer.ToStoreId.Value == 0)
            {
                notificationService.Notify(NotificationSeverity.Error, "Validation",
                    "Please select the To Store.");
                return false;
            }
            if (Transfer.StoreId == Transfer.ToStoreId)
            {
                notificationService.Notify(NotificationSeverity.Error, "Validation",
                    "From Store and To Store cannot be the same.");
                return false;
            }
            if (Transfer.TransferDate == default)
            {
                notificationService.Notify(NotificationSeverity.Error, "Validation",
                    "Please select a transfer date.");
                return false;
            }
            if (TransferDetails.Count == 0)
            {
                notificationService.Notify(NotificationSeverity.Error, "Validation",
                    "Please add at least one item to transfer.");
                return false;
            }
            return true;
        }


        // â”€â”€ Cancel / Navigation â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        protected void Cancel()
        {
            if (IsEditItemMode)
            {
                CancelEditItem();
                notificationService.Notify(NotificationSeverity.Info, "Cancelled",
                    "Edit cancelled. No changes were saved.");
            }
            else if (IsFromRequisitionMode)
            {
                NavigationManager.NavigateTo("/InvRequisitionList");
            }
            else
            {
                NavigationManager.NavigateTo("/TransferList");
            }
        }


        // â”€â”€ Clear / Reset â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        protected void ClearBarcodeSearch()
        {
            BarcodeSearchText = string.Empty;
            DisableItemFields = false;
            CurrentDetail = TransferService.CreateNewDetailLine();
            PreviewItems.Clear();
            PreviewGrid?.Reload();
            ResetSharedFields();
            StateHasChanged();
        }

        protected void ResetLeftPanel()
        {
            if (IsFromRequisitionMode)
            {
                NavigationManager.NavigateTo("/InvRequisitionList");
                return;
            }
            Transfer.StoreId = null;
            Transfer.ToStoreId = null;
            Transfer.TransTypeID = 0;
            Transfer.DeliveryTypeId = 0;
            Transfer.DeliveryAddress = null;
            Transfer.RequisitionID = null;
            Transfer.Comments = null;
            ToStores = Stores.ToList();

            CurrentDetail = TransferService.CreateNewDetailLine();
            BarcodeSearchText = string.Empty;
            ScanBarcodeText = string.Empty;
            DisableItemFields = false;
            PreviewItems.Clear();
            PreviewGrid?.Reload();
            ResetSharedFields();
            StateHasChanged();
        }


        // â”€â”€ Helpers â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        private bool HasUnsavedData()
        {
            return PreviewItems.Any()
                || TransferDetails.Any()
                || Transfer.ToStoreId.HasValue
                || Transfer.TransTypeID != 0
                || Transfer.DeliveryTypeId != 0
                || !string.IsNullOrWhiteSpace(Transfer.DeliveryAddress)
                || !string.IsNullOrWhiteSpace(Transfer.Comments)
                || Transfer.RequisitionID.HasValue
                || !string.IsNullOrWhiteSpace(SharedSerialNo)
                || !string.IsNullOrWhiteSpace(SharedCreatedRemarks)
                || SharedIssueQty.HasValue
                || !string.IsNullOrWhiteSpace(BarcodeSearchText)
                || !string.IsNullOrWhiteSpace(ScanBarcodeText)
                || !string.IsNullOrWhiteSpace(PurchaseInvoiceNo);
        }
        protected async Task TryResetLeftPanel()
        {
            if (!HasUnsavedData())
            {
                ResetLeftPanel();
                return;
            }

            var confirmed = await dialogService.Confirm(
                "All unsaved data will be lost. Are you sure you want to reset the form?",
                "Reset Form?",
                new ConfirmOptions
                {
                    OkButtonText = "Yes, Reset",
                    CancelButtonText = "No, Keep Data",
                    CloseDialogOnOverlayClick = true
                }) ?? false;

            if (confirmed)
                //ResetLeftPanel();
                await OnInitializedAsync();
        }
        private void ResetSharedFields()
        {
            SharedIssueQty = null;
            SharedSerialNo = string.Empty;
            SharedCreatedRemarks = string.Empty;
        }
        // â”€â”€ Helper: check if a store is Head Office â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // â”€â”€ Helper: check if a store is Head Office â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        private bool IsHeadOfficeStore(int? storeId)
        {
            if (!storeId.HasValue) return false;
            var store = Stores.FirstOrDefault(s => s.Id == storeId.Value);
            return store != null &&
                   store.Name.Contains("Head Office", StringComparison.OrdinalIgnoreCase);
        }

        // â”€â”€ Load items â€” all for Head Office, filtered for branch â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        private async Task LoadItemsForStore(int? storeId)
        {
            if (!storeId.HasValue || storeId.Value == 0)
            {
                AvailableItems = new List<ItemDTO>();
                StateHasChanged();
                return;
            }

            try
            {
                if (IsHeadOfficeStore(storeId))
                {
                    // Head Office â†’ load ALL items
                    AvailableItems = await _serviceUnitOfWork.ItemService.GetItems()
                                     ?? new List<ItemDTO>();
                }
                else
                {
                    // Branch store â†’ load only their stock
                    AvailableItems = await _serviceUnitOfWork.ItemService.GetItemsByStoreId(storeId.Value)
                                     ?? new List<ItemDTO>();
                }

                // Hide items with no stock in the current store
                AvailableItems = AvailableItems.Where(i => i.CurrentStock > 0).ToList();
            }
            catch (Exception ex)
            {
                notificationService.Notify(
                    NotificationSeverity.Error,
                    "Error",
                    $"Failed to load items: {ex.Message}");
                AvailableItems = new List<ItemDTO>();
            }

            StateHasChanged();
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
        public void Dispose()
        {
            ItemsGrid?.Dispose();
            NavigationGuard.IsGuardActive = false;
        }
    }
}