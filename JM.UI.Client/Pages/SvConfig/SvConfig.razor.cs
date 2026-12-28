using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JM.UI.DataService.DAL.SvConfig;
using JM.UI.Entities.Model.SvConfig;
using JM.UI.Entities.Services;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace JM.UI.Client.Pages.SvConfig
{
    // SV Config screen: loads store/year/month options from the API, shows the
    // daily SV split and saves the full month atomically.
    public partial class SvConfigComponent : PosComponentBase
    {
        [Inject] public ISvConfigRepository SvConfigRepo { get; set; } = default!;

        protected bool IsLoading { get; set; } = true;
        protected bool IsSaving { get; set; }
        protected bool IsError { get; set; }
        protected string StatusMessage { get; set; } = "";
        protected bool CanSelectAnyStore { get; set; }

        protected List<SvConfigOptionsStoreModel> Stores { get; set; } = new();
        protected List<int> Years { get; set; } = new();
        protected Dictionary<int, List<int>> MonthsByYear { get; set; } = new();
        protected int SelectedStoreId { get; set; }
        protected int SelectedYear { get; set; }
        protected int SelectedMonth { get; set; }
        protected decimal SvAmount { get; set; }
        protected List<SvConfigDayModel> Days { get; set; } = new();
        protected List<SvConfigLogModel> Logs { get; set; } = new();

        protected List<int> Months => MonthsByYear.TryGetValue(SelectedYear, out var m) ? m : new List<int>();

        protected static string MonthName(int month) =>
            month >= 1 && month <= 12
                ? new DateTime(2000, month, 1).ToString("MMMM", System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;

        protected override async Task OnInitializedAsync()
        {
            await TokenService.InitializeTokenAsync();
            await LoadOptionsAsync();
            IsLoading = false;
            await LoadAsync();
        }

        private async Task LoadOptionsAsync()
        {
            var opts = await SvConfigRepo.GetOptionsAsync();
            if (opts == null) return;
            Stores = opts.Stores;
            Years = opts.Years;
            MonthsByYear = opts.MonthsByYear;
            CanSelectAnyStore = opts.IsAdmin;
            SelectedStoreId = opts.IsAdmin ? (Stores.FirstOrDefault()?.Id ?? 0) : opts.UserStoreId;
            if (Years.Count > 0) SelectedYear = Years[0];
            if (Months.Count > 0) SelectedMonth = Months[0];
        }

        protected async Task OnSelectionChanged()
        {
            if (!Months.Contains(SelectedMonth) && Months.Count > 0) SelectedMonth = Months[0];
            Days.Clear();
            Logs.Clear();
            SvAmount = 0;
            StatusMessage = "";
            await LoadAsync();
        }

        protected async Task OnYearChanged()
        {
            if (!Months.Contains(SelectedMonth) && Months.Count > 0) SelectedMonth = Months[0];
            await OnSelectionChanged();
        }

        protected async Task OnSvAmountChanged()
        {
            if (SvAmount <= 0) return;
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            long totalPaisa = (long)Math.Round(SvAmount * 100);
            var arr = SvConfigDistributor.Distribute(totalPaisa, daysInMonth, new Random());
            Days = arr.Select((a, i) => new SvConfigDayModel { Day = i + 1, Amount = a / 100m }).ToList();
            StatusMessage = "";
        }

        protected void RecalcTotal()
        {
            SvAmount = Days.Sum(d => d.Amount);
        }

        protected async Task LoadAsync()
        {
            IsLoading = true;
            try
            {
                if (SelectedStoreId <= 0 || SelectedYear == 0 || SelectedMonth == 0) return;
                var rec = await SvConfigRepo.GetAsync(SelectedStoreId, SelectedYear, SelectedMonth);
                if (rec != null && rec.Id > 0)
                {
                    SvAmount = rec.SvAmount;
                    Days = rec.Days;
                    Logs = rec.Logs;
                    StatusMessage = "";
                    IsError = false;
                }
                else
                {
                    SvAmount = 0;
                    Days = new();
                    Logs = new();
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message);
            }
            finally
            {
                IsLoading = false;
                StateHasChanged();
            }
        }

        protected async Task SaveAsync()
        {
            if (Days.Any(d => d.Amount < 0))
            {
                IsError = true;
                StatusMessage = "No negative values allowed.";
                return;
            }
            IsSaving = true;
            IsError = false;
            StatusMessage = "";
            try
            {
                var payload = new
                {
                    storeId = SelectedStoreId,
                    year = SelectedYear,
                    month = SelectedMonth,
                    svAmount = SvAmount,
                    days = Days.Select(d => new { day = d.Day, amount = d.Amount }).ToList()
                };
                var result = await SvConfigRepo.SaveAsync(payload);
                if (result == "Saved")
                {
                    StatusMessage = "Saved";
                    IsError = false;
                    await LoadAsync();
                    notificationService.Notify(NotificationSeverity.Success, "Saved", "SV Config saved.");
                }
                else
                {
                    IsError = true;
                    StatusMessage = result;
                    notificationService.Notify(NotificationSeverity.Error, "Save failed", result);
                }
            }
            catch (Exception ex)
            {
                IsError = true;
                StatusMessage = ex.Message;
                notificationService.Notify(NotificationSeverity.Error, "Save failed", ex.Message);
            }
            finally
            {
                IsSaving = false;
                StateHasChanged();
            }
        }
    }
}
