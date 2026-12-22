using JM.UI.Entities.Model.Stock;
using JM.UI.Entities.Model.StockReport_D;

namespace JM.UI.DataService.DAL.Stock;

public interface IStockRepository
{
    Task<IEnumerable<StockLedgerDTO>> GetStockLedger(
        DateTime? fromDate, DateTime? toDate, int? itemId, int? storeId,
        int? groupId, int? subGroupId, int? designId, int? brandId,
        string? searchTerm = null, string? oldBarcodeSearch = null);

    Task<ItemStatementDTO> GetItemStatement(
        string baseBarcode, DateTime? fromDate, DateTime? toDate);

    Task<StockAgingReportDTO> GetStockAging(
        int? groupId = null, int? brandId = null, string? agingBucket = null,
        int? sourceStoreId = null, string? search = null, bool includeHealthy = false);
}