/* ============================================================================
   Counter Day-End Closing - MFS / Bank-POS classification fix
   - FinancialAccountTypes: 1 = MFS, 2 = Bank/POS (see SmsNotifier, Treasury,
     ReportingRepo, PosSettlement - all read 1 as MFS and 2 as Bank/POS).
   - usp_CounterDaySnapshot had the two buckets swapped: payments made through
     MFS accounts (type 1, e.g. bKash) were reported as Bank/POS and bank/card
     payments (type 2) as MFS. The expected-cash balance is NOT affected (both
     buckets are subtracted), only the reported split.
   - Redefines the proc only. No data is changed.
   Idempotent: safe to run again.
   ============================================================================ */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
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
        @UnpostedExpenseCount AS UnpostedExpenseCount;
END
GO

PRINT 'Recreated dbo.usp_CounterDaySnapshot (MFS = account type 1, Bank/POS = account type 2)';

/* ---------------------------------------------------------------------------
   Review only - saved closings keep the split that was written at close time.
   The expected cash (ClosingBalance) was never affected, only the MFS/BankPOS
   split. Uncomment to inspect historical rows before deciding on a backfill:

   SELECT Id, StoreId, CounterId, BusinessDate, MfsAmount, BankPosAmount
   FROM dbo.CounterClosings
   WHERE ISNULL(MfsAmount,0) <> 0 OR ISNULL(BankPosAmount,0) <> 0
   ORDER BY BusinessDate DESC, Id DESC;
   --------------------------------------------------------------------------- */
