/* ============================================================================
   Counter Day-End Closing - branch treasury + manual cash movements
   - Adds OtherCashIn/Out, ManualCashIn/Out to CounterClosings
   - Replaces usp_CounterDaySnapshot to include GL cash movements (111001,111002)
     for the store's branch, business day = dbo.fn_BusinessDate(e.created_at),
     excluding already-counted source systems (SALE,EXP,SPAY,PUR,REVERSAL).
     Store-level amounts (expenses, supplier cash, treasury) count only on the
     store's default counter to avoid multi-counter double counting.
   - Replaces usp_TryAutoCloseCounter to count treasury/manual activity and store
     the new columns. Existing CLOSED rows are NOT changed.
   Idempotent. Run against AFiSDb.
   ============================================================================ */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
GO

IF COL_LENGTH('dbo.CounterClosings','OtherCashIn') IS NULL
    ALTER TABLE dbo.CounterClosings ADD OtherCashIn DECIMAL(18,2) NOT NULL CONSTRAINT DF_CC_OtherCashIn DEFAULT (0);
IF COL_LENGTH('dbo.CounterClosings','OtherCashOut') IS NULL
    ALTER TABLE dbo.CounterClosings ADD OtherCashOut DECIMAL(18,2) NOT NULL CONSTRAINT DF_CC_OtherCashOut DEFAULT (0);
IF COL_LENGTH('dbo.CounterClosings','ManualCashIn') IS NULL
    ALTER TABLE dbo.CounterClosings ADD ManualCashIn DECIMAL(18,2) NOT NULL CONSTRAINT DF_CC_ManualCashIn DEFAULT (0);
IF COL_LENGTH('dbo.CounterClosings','ManualCashOut') IS NULL
    ALTER TABLE dbo.CounterClosings ADD ManualCashOut DECIMAL(18,2) NOT NULL CONSTRAINT DF_CC_ManualCashOut DEFAULT (0);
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
       FinancialAccountTypes: 1 = MFS, 2 = Bank/POS. The two buckets below were
       previously swapped, which showed bKash money as Bank/POS and vice versa. */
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
PRINT 'Recreated dbo.usp_CounterDaySnapshot (with branch treasury + manual movements)';
GO
IF OBJECT_ID('dbo.usp_TryAutoCloseCounter','P') IS NOT NULL
    DROP PROCEDURE dbo.usp_TryAutoCloseCounter;
GO
CREATE PROCEDURE dbo.usp_TryAutoCloseCounter
    @CounterId    INT,
    @BusinessDate DATE,
    @SystemUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @rc INT = 0;   -- 0 = skipped, 1 = closed

    IF @BusinessDate >= dbo.fn_BusinessDate(GETDATE())
        RETURN 0;

    IF EXISTS (SELECT 1 FROM dbo.CounterClosings
               WHERE CounterId = @CounterId AND BusinessDate = @BusinessDate AND Status = 'CLOSED')
        RETURN 0;

    DECLARE @storeId INT = (SELECT StoreId FROM dbo.SalesCounters WHERE Id = @CounterId);
    DECLARE @OwnerCounterId INT = (
        SELECT TOP 1 Id FROM dbo.SalesCounters
        WHERE StoreId = @storeId AND IsActive = 1
        ORDER BY CASE WHEN IsDefault = 1 THEN 0 ELSE 1 END, Id);
    DECLARE @CountStoreLevel BIT = CASE WHEN @CounterId = @OwnerCounterId THEN 1 ELSE 0 END;

    /* Has any POS / booking activity? */
    DECLARE @txnCount INT;
    SELECT @txnCount = COUNT(*) FROM (
        SELECT SaleMasterId FROM dbo.SalesMaster
        WHERE CounterId = @CounterId AND BusinessDate = @BusinessDate AND ISNULL(IsDeleted,0)=0
        UNION ALL
        SELECT BookingMasterId FROM dbo.BookingMaster
        WHERE CounterId = @CounterId AND BusinessDate = @BusinessDate AND ISNULL(IsDeleted,0)=0
    ) t;

    /* Or branch treasury cash movement on this business day (owner counter only)? */
    DECLARE @hasTreasury BIT = 0;
    IF @CountStoreLevel = 1
    BEGIN
        DECLARE @BranchId SMALLINT = (SELECT TOP 1 s.CostCenterId FROM dbo.Stores s WHERE s.Id = @storeId);
        IF @BranchId IS NOT NULL AND EXISTS (
            SELECT 1
            FROM dbo.acc_vw_gl g
            JOIN dbo.acc_journal_entry e ON e.entry_id = g.entry_id
            JOIN dbo.acc_account a ON a.account_id = g.account_id
            WHERE g.branch_id = @BranchId
              AND a.code IN ('111001','111002')
              AND g.status = 'POSTED'
              AND dbo.fn_BusinessDate(e.created_at) = @BusinessDate
              AND ISNULL(e.source_system,'') NOT IN ('SALE','EXP','SPAY','PUR','REVERSAL'))
            SET @hasTreasury = 1;
    END

    IF ISNULL(@txnCount,0) = 0 AND @hasTreasury = 0
        RETURN 0;

    DECLARE @lockResource NVARCHAR(100) = 'COUNTERCLOSE:' + CAST(@CounterId AS VARCHAR(10)) + ':' + CONVERT(VARCHAR(8), @BusinessDate, 112);

    DECLARE @snap TABLE (
        OpeningCash DECIMAL(18,2), AllIncome DECIMAL(18,2), CashIncome DECIMAL(18,2),
        BankPosAmount DECIMAL(18,2), MfsAmount DECIMAL(18,2), CashExpense DECIMAL(18,2),
        SupplierCashOut DECIMAL(18,2), OtherCashIn DECIMAL(18,2), OtherCashOut DECIMAL(18,2),
        ManualCashIn DECIMAL(18,2), ManualCashOut DECIMAL(18,2), ClosingBalance DECIMAL(18,2),
        CashTxnCount INT, TransactionCount INT, PendingDraftCount INT, UnpostedExpenseCount INT
    );
    INSERT INTO @snap
    EXEC dbo.usp_CounterDaySnapshot
         @StoreId = @storeId,
         @CounterId = @CounterId,
         @BusinessDate = @BusinessDate;

    DECLARE @OpeningCash DECIMAL(18,2), @AllIncome DECIMAL(18,2), @BankPos DECIMAL(18,2),
            @Mfs DECIMAL(18,2), @CashExpense DECIMAL(18,2), @SupplierCashOut DECIMAL(18,2),
            @OtherCashIn DECIMAL(18,2), @OtherCashOut DECIMAL(18,2),
            @ManualCashIn DECIMAL(18,2), @ManualCashOut DECIMAL(18,2),
            @ClosingBalance DECIMAL(18,2), @CashSales DECIMAL(18,2),
            @PendingDraftCount INT, @UnpostedExpenseCount INT;

    SELECT @OpeningCash = OpeningCash, @AllIncome = AllIncome, @CashSales = CashIncome,
           @BankPos = BankPosAmount, @Mfs = MfsAmount, @CashExpense = CashExpense,
           @SupplierCashOut = SupplierCashOut, @OtherCashIn = OtherCashIn, @OtherCashOut = OtherCashOut,
           @ManualCashIn = ManualCashIn, @ManualCashOut = ManualCashOut,
           @ClosingBalance = ClosingBalance,
           @PendingDraftCount = PendingDraftCount, @UnpostedExpenseCount = UnpostedExpenseCount
    FROM @snap;

    BEGIN TRY
        BEGIN TRAN;
        EXEC sys.sp_getapplock @Resource = @lockResource,
             @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;

        IF EXISTS (SELECT 1 FROM dbo.CounterClosings
                   WHERE CounterId = @CounterId AND BusinessDate = @BusinessDate AND Status = 'CLOSED')
        BEGIN
            ROLLBACK TRAN;
            RETURN 0;
        END

        INSERT INTO dbo.CounterClosings
            (StoreId, CounterId, BusinessDate, PeriodStart, PeriodEnd,
             OpeningCash, CashSales, CashIn, CashOut, ExpectedCash,
             ActualCash, Difference, Note, PaymentSummaryJson,
             ClosedBy, ClosedAt, Status,
             AllIncome, BankPosAmount, MfsAmount, CashExpense, SupplierCashOut, IsAutoClosed,
             OtherCashIn, OtherCashOut, ManualCashIn, ManualCashOut)
        VALUES
            (@storeId, @CounterId, @BusinessDate,
             DATEADD(HOUR,6,CAST(@BusinessDate AS DATETIME)), DATEADD(HOUR,30,CAST(@BusinessDate AS DATETIME)),
             @OpeningCash, @CashSales,
             @OtherCashIn + @ManualCashIn,
             @CashExpense + @SupplierCashOut + @OtherCashOut + @ManualCashOut,
             @ClosingBalance,
             @ClosingBalance, 0,
             'Auto-closed by system at day end (' + CAST(@PendingDraftCount AS VARCHAR(10)) + ' draft(s), '
                + CAST(@UnpostedExpenseCount AS VARCHAR(10)) + ' unposted expense(s)).',
             NULL, @SystemUserId, GETDATE(), 'CLOSED',
             @AllIncome, @BankPos, @Mfs, @CashExpense, @SupplierCashOut, 1,
             @OtherCashIn, @OtherCashOut, @ManualCashIn, @ManualCashOut);

        COMMIT TRAN;
        SET @rc = 1;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        SET @rc = 0;
    END CATCH

    RETURN @rc;
END
GO
PRINT 'Recreated dbo.usp_TryAutoCloseCounter (treasury-aware)';
GO
