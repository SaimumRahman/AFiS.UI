using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JM.UI.Entities.Model.SvConfig;

namespace JM.UI.DataService.DAL.SvConfig
{
    public interface ISvConfigRepository
    {
        Task<SvConfigOptionsModel?> GetOptionsAsync();
        Task<SvConfigModel?> GetAsync(int storeId, int year, int month);
        Task<string> SaveAsync(object payload);
        Task<List<SalesSvDailyModel>> GetSalesSvReportAsync(DateTime fromDate, DateTime toDate, int? storeId);
    }
}
