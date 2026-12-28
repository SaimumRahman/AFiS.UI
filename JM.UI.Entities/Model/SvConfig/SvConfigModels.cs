using System;
using System.Collections.Generic;

namespace JM.UI.Entities.Model.SvConfig
{
    // UI models for the SV Config page (kept in sync with the API DTOs).
    public class SvConfigDayModel { public int Day { get; set; } public decimal Amount { get; set; } }
    public class SvConfigLogModel { public int UserId { get; set; } public string UserName { get; set; } = ""; public DateTime SavedAt { get; set; } }
    public class SvConfigModel
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal SvAmount { get; set; }
        public List<SvConfigDayModel> Days { get; set; } = new();
        public List<SvConfigLogModel> Logs { get; set; } = new();
    }
    // One daily row of the Sales SV Report.
    public class SalesSvDailyModel
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; } = "";
        public DateTime BusinessDate { get; set; }
        public decimal SvTarget { get; set; }
        public int InvoiceCount { get; set; }
        public decimal NetSales { get; set; }
        public decimal VatAmount { get; set; }
    }
    public class SvConfigOptionsStoreModel { public int Id { get; set; } public string Name { get; set; } = ""; public string Code { get; set; } = ""; }
    public class SvConfigOptionsModel
    {
        public List<SvConfigOptionsStoreModel> Stores { get; set; } = new();
        public List<int> Years { get; set; } = new();
        public Dictionary<int, List<int>> MonthsByYear { get; set; } = new();
        public bool IsAdmin { get; set; }
        public int UserStoreId { get; set; }
    }
}
