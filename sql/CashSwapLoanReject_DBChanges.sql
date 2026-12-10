/* ============================================================================
   Cash Swap / Branch Loan - recipient reject + pending visibility
   - AccCashSwap / AccBranchLoan gain RejectedBy, RejectedDate, RejectReason.
   - usp_CounterDaySnapshot gains four INFORMATIONAL outputs:
       PendingSwapOut / PendingSwapIn   - cash swaps in transit
       PendingLoanOut / PendingLoanIn   - branch loans pending acceptance
     They never change ClosingBalance: the sender's cash-out is already posted
     at send time, the recipient is credited only when it accepts.
   Idempotent. Run against AFiSDb.
   ============================================================================ */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
GO

IF COL_LENGTH('dbo.AccCashSwap','RejectedBy') IS NULL
    ALTER TABLE dbo.AccCashSwap ADD RejectedBy INT NULL;
IF COL_LENGTH('dbo.AccCashSwap','RejectedDate') IS NULL
    ALTER TABLE dbo.AccCashSwap ADD RejectedDate DATETIME NULL;
IF COL_LENGTH('dbo.AccCashSwap','RejectReason') IS NULL
    ALTER TABLE dbo.AccCashSwap ADD RejectReason NVARCHAR(300) NULL;
IF COL_LENGTH('dbo.AccBranchLoan','RejectedBy') IS NULL
    ALTER TABLE dbo.AccBranchLoan ADD RejectedBy INT NULL;
IF COL_LENGTH('dbo.AccBranchLoan','RejectedDate') IS NULL
    ALTER TABLE dbo.AccBranchLoan ADD RejectedDate DATETIME NULL;
IF COL_LENGTH('dbo.AccBranchLoan','RejectReason') IS NULL
    ALTER TABLE dbo.AccBranchLoan ADD RejectReason NVARCHAR(300) NULL;
GO

IF OBJECT_ID('dbo.usp_CounterDaySnapshot','P') IS NOT NULL
    DROP PROCEDURE dbo.usp_CounterDaySnapshot;
GO
CREATE PROCEDURE dbo.usp_CounterDaySnapshot
    @StoreId     INT,
    @CounterId   INT,
    @BusinessDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @OpeningCash DECIMAL(18,2) = 0;
    SELECT TOP 1 @OpeningCash = ActualCash
    FROM dbo.CounterClosings
    WHERE CounterId = @CounterId
      AND BusinessDate < @BusinessDate
      AND Status = 'CLOSED'
    ORDER BY BusinessDate DESC, Id DESC;

    DECLARE @OwnerCounterId INT = (
        SELECT TOP 1 Id FROM dbo.SalesCounters
        WHERE StoreId = @StoreId AND IsActive = 1
        ORDER BY CASE WHEN IsDefault = 1 THEN 0 ELSE 1 END, Id);
    DECLARE @CountStoreLevel BIT = CASE WHEN @CounterId = @OwnerCounterId THEN 1 ELSE 0 END;

    DECLARE @AllIncome    DECIMAL(18,2) = 0;
    DECLARE @CashIncome   DECIMAL(18,2) = 0;
    DECLARE @BankPos      DECIMAL(18,2) = 0;
    DECLARE @Mfs          DECIMAL(18,2) = 0;
    DECLARE @CashTxnCount INT = 0;

    /* POS income is counter-scoped (PaymentTransaction carries CounterId).
       FinancialAccountTypes: 1 = MFS, 2 = Bank/POS. */
    SELECT @AllIncome    = ISNULL(SUM(pt.PaidAmount),0),
           @CashIncome   = ISNULL(SUM(CASE WHEN ISNULL(fa.FinancialAccountTypeId,0) NOT IN (1,2) THEN pt.PaidAmount ELSE 0 END),0),
           @BankPos      = ISNULL(SUM(CASE WHEN fa.FinancialAccountTypeId = 2 THEN pt.PaidAmount ELSE 0 END),0),
           @Mfs          = ISNULL(SUM(CASE WHEN fa.FinancialAccountTypeId = 1 THEN pt.PaidAmount ELSE 0 END),0),
           @CashTxnCount = COUNT(CASE WHEN ISNULL(fa.FinancialAccountTypeId,0) NOT IN (1,2) THEN 1 END)
    FROM dbo.PaymentTransaction pt
    LEFT JOIN dbo.FinancialAccounts fa ON fa.Id = pt.TransactionTypeId AND pt.TransactionTypeId > 0
    WHERE ISNULL(pt.IsDeleted,0) = 0
      AND pt.CounterId   = @CounterId
      AND pt.BusinessDate = @BusinessDate;

    DECLARE @CashExpense DECIMAL(18,2) = 0;
    DECLARE @UnpostedExpenseCount INT = 0;

    /* Store-level expenses: count once (default/owner counter) to avoid double count. */
    SELECT @CashExpense = CASE WHEN @CountStoreLevel = 1 THEN ISNULL(SUM(de.Amount),0) ELSE 0 END
    FROM dbo.DailyExpenses de
    LEFT JOIN dbo.FinancialAccounts fa ON fa.Id = de.FinancialAccountId
    WHERE de.StoreId = @StoreId
      AND CAST(de.ExpenseDate AS DATE) = @BusinessDate
      AND ISNULL(de.IsDeleted,0) = 0
      AND de.IsPosted = 1
      AND (de.FinancialAccountId IS NULL OR ISNULL(fa.FinancialAccountTypeId,0) NOT IN (1,2));

    SELECT @UnpostedExpenseCount = CASE WHEN @CountStoreLevel = 1 THEN COUNT(*) ELSE 0 END
    FROM dbo.DailyExpenses
    WHERE StoreId = @StoreId
      AND CAST(ExpenseDate AS DATE) = @BusinessDate
      AND ISNULL(IsDeleted,0) = 0
      AND IsPosted = 0;

    DECLARE @SupplierCashOut DECIMAL(18,2) = 0;

    SELECT @SupplierCashOut = CASE WHEN @CountStoreLevel = 1 THEN ISNULL(SUM(sp.PaymentAmount),0) ELSE 0 END
    FROM dbo.SupplierPayments sp
    LEFT JOIN dbo.FinancialAccounts fa ON fa.Id = sp.FinancialAccountId
    WHERE sp.StoreId = @StoreId
      AND dbo.fn_BusinessDate(sp.PaymentDate) = @BusinessDate
      AND (sp.FinancialAccountId IS NULL OR ISNULL(fa.FinancialAccountTypeId,0) NOT IN (1,2)
           OR sp.PaymentMethod = 'Cash');

    /* Branch-level treasury cash movement (GL 111001 + 111002), this branch only.
       Excludes source systems already counted from operational tables.
       Posting time drives the business day so a 04:32 posting lands on the prior day. */
    DECLARE @OtherCashIn DECIMAL(18,2) = 0;
    DECLARE @OtherCashOut DECIMAL(18,2) = 0;
    IF @CountStoreLevel = 1
    BEGIN
        DECLARE @BranchId SMALLINT = (SELECT TOP 1 s.CostCenterId FROM dbo.Stores s WHERE s.Id = @StoreId);
        IF @BranchId IS NOT NULL
        BEGIN
            ;WITH cashgl AS (
                SELECT (ISNULL(g.debit,0) - ISNULL(g.credit,0)) AS NetAmt
                FROM dbo.acc_vw_gl g
                JOIN dbo.acc_journal_entry e ON e.entry_id = g.entry_id
                JOIN dbo.acc_account a ON a.account_id = g.account_id
                WHERE g.branch_id = @BranchId
                  AND a.code IN ('111001','111002')
                  AND g.status = 'POSTED'
                  AND dbo.fn_BusinessDate(e.created_at) = @BusinessDate
                  AND ISNULL(e.source_system,'') NOT IN ('SALE','EXP','SPAY','PUR','REVERSAL')
            )
            SELECT @OtherCashIn  = ISNULL(SUM(CASE WHEN NetAmt > 0 THEN NetAmt ELSE 0 END), 0),
                   @OtherCashOut = ISNULL(SUM(CASE WHEN NetAmt < 0 THEN ABS(NetAmt) ELSE 0 END), 0)
            FROM cashgl;
        END
    END

    /* Pending treasury documents of the day (informational only - never added to
       the balance). The sender's cash-out is already posted when it sends, the
       recipient is only credited when it accepts; a rejection reverses the sender. */
    DECLARE @PendingSwapOut DECIMAL(18,2) = 0;
    DECLARE @PendingSwapIn  DECIMAL(18,2) = 0;
    DECLARE @PendingLoanOut DECIMAL(18,2) = 0;
    DECLARE @PendingLoanIn  DECIMAL(18,2) = 0;

    IF @CountStoreLevel = 1
    BEGIN
        SELECT @PendingSwapOut = ISNULL(SUM(CASE WHEN FromStoreId = @StoreId THEN Amount ELSE 0 END), 0),
               @PendingSwapIn  = ISNULL(SUM(CASE WHEN ToStoreId   = @StoreId THEN Amount ELSE 0 END), 0)
        FROM dbo.AccCashSwap
        WHERE Status = 'IN_TRANSIT'
          AND dbo.fn_BusinessDate(SentDate) = @BusinessDate;

        SELECT @PendingLoanOut = ISNULL(SUM(CASE WHEN SenderStoreId   = @StoreId THEN Amount ELSE 0 END), 0),
               @PendingLoanIn  = ISNULL(SUM(CASE WHEN ReceiverStoreId = @StoreId THEN Amount ELSE 0 END), 0)
        FROM dbo.AccBranchLoan
        WHERE Status = 'PENDING'
          AND dbo.fn_BusinessDate(SentDate) = @BusinessDate;
    END

    /* Manual drawer movements are attached to a stored closing; none exist for an open preview. */
    DECLARE @ManualCashIn DECIMAL(18,2) = 0;
    DECLARE @ManualCashOut DECIMAL(18,2) = 0;

    DECLARE @TransactionCount INT = 0;
    DECLARE @PendingDraftCount INT = 0;

    SELECT @TransactionCount = COUNT(*),
           @PendingDraftCount = ISNULL(SUM(CASE WHEN ISNULL(IsDraft,0)=1 THEN 1 ELSE 0 END),0)
    FROM (
        SELECT IsDraft FROM dbo.SalesMaster
        WHERE CounterId = @CounterId AND BusinessDate = @BusinessDate AND ISNULL(IsDeleted,0)=0
        UNION ALL
        SELECT IsDraft FROM dbo.BookingMaster
        WHERE CounterId = @CounterId AND BusinessDate = @BusinessDate AND ISNULL(IsDeleted,0)=0
    ) t;

    DECLARE @ClosingBalance DECIMAL(18,2) =
        @OpeningCash + @AllIncome + @OtherCashIn + @ManualCashIn
        - @CashExpense - @SupplierCashOut - @BankPos - @Mfs - @OtherCashOut - @ManualCashOut;

    SELECT
        @OpeningCash          AS OpeningCash,
        @AllIncome            AS AllIncome,
        @CashIncome           AS CashIncome,
        @BankPos              AS BankPosAmount,
        @Mfs                  AS MfsAmount,
        @CashExpense          AS CashExpense,
        @SupplierCashOut      AS SupplierCashOut,
        @OtherCashIn          AS OtherCashIn,
        @OtherCashOut         AS OtherCashOut,
        @ManualCashIn         AS ManualCashIn,
        @ManualCashOut        AS ManualCashOut,
        @ClosingBalance       AS ClosingBalance,
        @CashTxnCount         AS CashTxnCount,
        @TransactionCount     AS TransactionCount,
        @PendingDraftCount    AS PendingDraftCount,
        @UnpostedExpenseCount AS UnpostedExpenseCount,
        @PendingSwapOut       AS PendingSwapOut,
        @PendingSwapIn        AS PendingSwapIn,
        @PendingLoanOut       AS PendingLoanOut,
        @PendingLoanIn        AS PendingLoanIn;
END
GO

PRINT 'AccCashSwap/AccBranchLoan reject columns ready; usp_CounterDaySnapshot recreated with pending swap/loan outputs.';
