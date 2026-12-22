using System;
using System.Collections.Generic;

namespace JM.UI.Entities.Model.Reporting_D
{
    /// <summary>
    /// Ledger Report: every posted line of one parent ledger (and its
    /// descendants) between two dates, with a per-branch running balance that
    /// starts from the balance carried before From Date.
    /// </summary>
    public class LedgerReportDTO
    {
        public int AccountId { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal OpeningBalance { get; set; }
        public decimal TotalIn { get; set; }
        public decimal TotalOut { get; set; }
        public decimal ClosingBalance { get; set; }
        public List<LedgerReportBranchOpeningDTO> BranchOpenings { get; set; } = new();
        public List<LedgerReportRowDTO> Rows { get; set; } = new();
    }

    public class LedgerReportBranchOpeningDTO
    {
        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public decimal OpeningBalance { get; set; }
    }

    public class LedgerReportRowDTO
    {
        public long EntryId { get; set; }
        public long LineId { get; set; }
        public DateTime EntryDate { get; set; }
        public int BranchId { get; set; }
        public string BranchCode { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public decimal InAmount { get; set; }
        public decimal OutAmount { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal RunningBalance { get; set; }
    }
}
