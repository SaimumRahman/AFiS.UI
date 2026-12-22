using System;
using System.Collections.Generic;

namespace JM.UI.Entities.Model.CounterClosing
{
    public class CounterDTO
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public string? StoreName { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
    }

    public class SaveCounterDTO
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; } = true;
        public int UserId { get; set; }
        public string? UserName { get; set; }
    }

    public class CounterPaymentSummaryDTO
    {
        public int TransactionTypeId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public bool IsCash { get; set; }
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }

    public class CounterTransactionDTO
    {
        public int SaleMasterId { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal TotalBill { get; set; }
        public decimal PaidAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool? IsReturnExchange { get; set; }
        public bool IsDraft { get; set; }
        public bool IsBooking { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
    }

    public class CounterClosingSummaryRowDTO
    {
        public string ServedBy { get; set; } = string.Empty;
        public DateTime BusinessDate { get; set; }
        public string CashierName { get; set; } = string.Empty;
        public decimal PosSale { get; set; }
        public decimal Booking { get; set; }
        public decimal Discount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal Mfs { get; set; }
        public decimal BankPos { get; set; }
        public decimal Cash { get; set; }
    }

    public class CounterSalesmanSummaryDTO
    {
        public string Salesman { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public decimal Discount { get; set; }
        public decimal Net { get; set; }
        public bool NoSale { get; set; }
    }

    public class CounterExpenseRowDTO
    {
        public string VoucherNo { get; set; } = string.Empty;
        public string LedgerName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class CounterCashMovementDTO
    {
        public string Direction { get; set; } = "OUT"; // IN / OUT
        public decimal Amount { get; set; }
        public string? Reason { get; set; }
    }

    public class CounterCashLedgerRowDTO
    {
        public long EntryId { get; set; }
        public string VoucherType { get; set; } = string.Empty;
        public int VoucherNo { get; set; }
        public DateTime EntryDate { get; set; }
        public string SourceSystem { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
    }

    public class CounterClosingPreviewDTO
    {
        public int StoreId { get; set; }
        public string? StoreName { get; set; }
        public int CounterId { get; set; }
        public string? CounterName { get; set; }

        public DateTime BusinessDate { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        public bool IsClosed { get; set; }
        public long? ClosingId { get; set; }
        public string? ClosingStatus { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string? ClosedByName { get; set; }
        public decimal? ActualCash { get; set; }
        public decimal? Difference { get; set; }
        public string? Note { get; set; }

        public decimal OpeningCash { get; set; }
        public decimal CashSales { get; set; }
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
        public decimal ExpectedCash { get; set; }

        public decimal AllIncome { get; set; }
        public decimal CashIncome { get; set; }
        public decimal BankPosAmount { get; set; }
        public decimal MfsAmount { get; set; }
        public decimal CashExpense { get; set; }
        public decimal SupplierCashOut { get; set; }
        public decimal OtherCashIn { get; set; }
        public decimal OtherCashOut { get; set; }
        public decimal ManualCashIn { get; set; }
        public decimal ManualCashOut { get; set; }
        public decimal ClosingBalance { get; set; }

        // Pending treasury documents of the day (informational - not part of the
        // balance). Out amounts are already deducted from the sender's drawer;
        // In amounts are only added when the receiver accepts.
        public decimal PendingSwapOut { get; set; }
        public decimal PendingSwapIn { get; set; }
        public decimal PendingLoanOut { get; set; }
        public decimal PendingLoanIn { get; set; }

        public int CashTransactionCount { get; set; }
        public decimal NonCashTotal { get; set; }
        public int PendingCount { get; set; }
        public int PendingDraftCount { get; set; }
        public int UnpostedExpenseCount { get; set; }

        /// <summary>Unposted daily-expense vouchers of the day; they block the closing.</summary>
        public List<CounterExpenseRowDTO> UnpostedVouchers { get; set; } = new();

        public List<CounterPaymentSummaryDTO> PaymentSummary { get; set; } = new();
        public List<CounterPaymentSummaryDTO> CashOutSummary { get; set; } = new();
        public List<CounterTransactionDTO> Transactions { get; set; } = new();
        public List<CounterClosingSummaryRowDTO> SummaryRows { get; set; } = new();
        public List<CounterSalesmanSummaryDTO> SalesmanSummary { get; set; } = new();
        public List<CounterExpenseRowDTO> Expenses { get; set; } = new();
        public List<CounterCashMovementDTO> CashMovements { get; set; } = new();
        public List<CounterCashLedgerRowDTO> CashLedgerRows { get; set; } = new();

        /// <summary>True on the store's default/owner counter, where branch treasury is counted.</summary>
        public bool IsStoreOwnerCounter { get; set; }
    }

    public class CounterClosingDTO
    {
        public long Id { get; set; }
        public int StoreId { get; set; }
        public string? StoreName { get; set; }
        public int CounterId { get; set; }
        public string? CounterName { get; set; }
        public DateTime BusinessDate { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        public decimal OpeningCash { get; set; }
        public decimal CashSales { get; set; }
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
        public decimal ExpectedCash { get; set; }
        public decimal ActualCash { get; set; }
        public decimal Difference { get; set; }

        public decimal AllIncome { get; set; }
        public decimal BankPosAmount { get; set; }
        public decimal MfsAmount { get; set; }
        public decimal CashExpense { get; set; }
        public decimal SupplierCashOut { get; set; }
        public decimal OtherCashIn { get; set; }
        public decimal OtherCashOut { get; set; }
        public decimal ManualCashIn { get; set; }
        public decimal ManualCashOut { get; set; }
        public bool IsAutoClosed { get; set; }

        public string? Note { get; set; }
        public int ClosedBy { get; set; }
        public string? ClosedByName { get; set; }
        public DateTime ClosedAt { get; set; }

        public string Status { get; set; } = "CLOSED";
        public int? ReopenedBy { get; set; }
        public string? ReopenedByName { get; set; }
        public DateTime? ReopenedAt { get; set; }
        public string? ReopenReason { get; set; }
    }

    public class SubmitCounterCloseDTO
    {
        public int StoreId { get; set; }
        public int CounterId { get; set; }
        public DateTime BusinessDate { get; set; }
        public decimal ActualCash { get; set; }
        public string? Note { get; set; }
        public int ClosedBy { get; set; }
        public string? ClosedByName { get; set; }
        public List<CounterCashMovementDTO> CashMovements { get; set; } = new();
    }

    public class ReopenCounterCloseDTO
    {
        public long ClosingId { get; set; }
        public int ReopenedBy { get; set; }
        public string? ReopenedByName { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
