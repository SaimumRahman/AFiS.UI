using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JM.UI.Entities.Model.StockAudit;

namespace JM.UI.DataService.DAL.StockAudit
{
    public interface IStockAuditRepository
    {
        Task<List<SaAuditHeaderModel>> GetListAsync(int? storeId, string? status);
        Task<List<SaAuditHeaderModel>> GetHistoryAsync(int? storeId, int? groupId, int? productId, int? subProductId);
        Task<SaAuditDetailModel?> GetAsync(int auditId, bool blind);
        Task<int> StartAsync(int storeId, int? groupId, int? productId, int? subProductId);
        Task<bool> RecordCountAsync(int auditId, int itemId, decimal qty, string flag, decimal flagQty, string? note);
        Task<bool> ConfirmZeroAsync(int auditId, int itemId);
        Task<bool> SubmitAsync(int auditId);
        Task<bool> CancelAsync(int auditId);
        Task<bool> RecountAsync(int auditId, List<int> itemIds);
        Task<bool> ManagerAcceptAsync(int auditId);
        Task<bool> DirectorAcceptAsync(int auditId);
        Task<bool> RejectAsync(int auditId, string reason);
        Task<List<SaAuditLogModel>> GetLogAsync(int auditId);
        Task<SaVoucherModel?> GetVoucherAsync(int auditId);
    }
}
