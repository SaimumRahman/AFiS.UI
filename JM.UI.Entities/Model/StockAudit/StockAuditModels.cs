using System;
using System.Collections.Generic;

namespace JM.UI.Entities.Model.StockAudit
{
    public class SaAuditHeaderModel
    {
        public int AuditId { get; set; }
        public string AuditNo { get; set; } = "";
        public int StoreId { get; set; }
        public string BranchCode { get; set; } = "";
        public string Status { get; set; } = "counting";
        public int? ScopeGroupId { get; set; }
        public int? ScopeProductId { get; set; }
        public int? ScopeSubId { get; set; }
        public string ScopeLabel { get; set; } = "";
        public int StartedBy { get; set; }
        public string StartedByName { get; set; } = "";
        public DateTime StartedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string? VoucherNo { get; set; }
    public DateTime? CancelledAt { get; set; }
    public int? CancelledBy { get; set; }
    public string? CancelReason { get; set; }
    }

    public class SaAuditLineModel
    {
        public int LineId { get; set; }
        public int ItemId { get; set; }
        public string ItemCode { get; set; } = "";
        public string ItemName { get; set; } = "";
        public int? GroupId { get; set; }
        public int? SubGroupId { get; set; }
        public int? DesignId { get; set; }
        public decimal? SystemQty { get; set; }
        public decimal? SystemCost { get; set; }
        public decimal? CountedQty { get; set; }
        public decimal DamagedQty { get; set; }
        public decimal NeedWashQty { get; set; }
        public decimal OtherQty { get; set; }
        public string? OtherNote { get; set; }
        public decimal? Diff { get; set; }
        public decimal? Value { get; set; }
    }

    public class SaAuditDetailModel
    {
        public SaAuditHeaderModel Header { get; set; } = new();
        public List<SaAuditLineModel> Lines { get; set; } = new();
        public decimal ShortageValue { get; set; }
        public decimal ExcessValue { get; set; }
        public decimal AbsVariance { get; set; }
        public decimal NetVariance { get; set; }
        public bool IsBlind { get; set; }
    }

    public class SaAuditLogModel
    {
        public int LogId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string Role { get; set; } = "";
        public string Action { get; set; } = "";
        public string? Detail { get; set; }
        public DateTime Time { get; set; }
    }

    public class SaVoucherLineModel
    {
        public string ItemName { get; set; } = "";
        public int Diff { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Value { get; set; }
        public string Impact { get; set; } = "";
    }

    public class SaVoucherModel
    {
        public string VoucherNo { get; set; } = "";
        public string ApprovedBy { get; set; } = "";
        public DateTime ApprovedAt { get; set; }
        public string AuditNo { get; set; } = "";
        public string Branch { get; set; } = "";
        public string Scope { get; set; } = "";
        public List<SaVoucherLineModel> Lines { get; set; } = new();
    }
}
