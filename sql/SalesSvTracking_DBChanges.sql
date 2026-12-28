/*
 * Sales SV tracking - schema, flagging procedure, auto-close hook, report route
 * ==========================================================================
 * Purpose:
 *   After a store's business day is fully closed (all active counters CLOSED)
 *   and an SV Config daily amount exists for that store/date, flag the fully
 *   paid sales invoices/details for that day as included in SV. Snapshot the
 *   item group's VAT percentage on each sales detail and compute SV VAT amount.
 *   Flags are frozen (a reopen does not clear them).
 *
 * Naming: only SV / Sv identifiers are used for the new feature.
 * Idempotent, single transaction, XACT_ABORT.
 * ==========================================================================
 */

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    /* ---------- Columns on SalesMaster ---------- */
    IF COL_LENGTH(N'dbo.SalesMaster', N'IsSvIncluded') IS NULL
        ALTER TABLE dbo.SalesMaster ADD IsSvIncluded BIT NOT NULL CONSTRAINT DF_SalesMaster_IsSvIncluded DEFAULT (0);
    IF COL_LENGTH(N'dbo.SalesMaster', N'SvConfigDayId') IS NULL
        ALTER TABLE dbo.SalesMaster ADD SvConfigDayId INT NULL;
    IF COL_LENGTH(N'dbo.SalesMaster', N'SvIncludedAt') IS NULL
        ALTER TABLE dbo.SalesMaster ADD SvIncludedAt DATETIME NULL;
    IF COL_LENGTH(N'dbo.SalesMaster', N'SvIncludedBy') IS NULL
        ALTER TABLE dbo.SalesMaster ADD SvIncludedBy INT NULL;

    /* ---------- Columns on SalesDetails ---------- */
    IF COL_LENGTH(N'dbo.SalesDetails', N'IsSvIncluded') IS NULL
        ALTER TABLE dbo.SalesDetails ADD IsSvIncluded BIT NOT NULL CONSTRAINT DF_SalesDetails_IsSvIncluded DEFAULT (0);
    IF COL_LENGTH(N'dbo.SalesDetails', N'SvPercent') IS NULL
        ALTER TABLE dbo.SalesDetails ADD SvPercent DECIMAL(9,4) NULL;
    IF COL_LENGTH(N'dbo.SalesDetails', N'SvVatAmount') IS NULL
        ALTER TABLE dbo.SalesDetails ADD SvVatAmount DECIMAL(18,2) NULL;

    /* ---------- Index ---------- */
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SalesMaster_Sv' AND object_id = OBJECT_ID(N'dbo.SalesMaster'))
        CREATE NONCLUSTERED INDEX IX_SalesMaster_Sv
            ON dbo.SalesMaster (StoreId, BusinessDate, IsSvIncluded)
            INCLUDE (IsPaid, IsDraft, IsDeleted);

    /* ---------- Flagging procedure ---------- */
    EXEC(N'
CREATE OR ALTER PROCEDURE dbo.usp_SvFlagClosedDaySales
    @StoreId      INT,
    @BusinessDate DATE,
    @UserId       INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @StoreId IS NULL OR @StoreId <= 0 OR @BusinessDate IS NULL
        RETURN;

    /* Every active counter of the store must be CLOSED for this business date. */
    IF EXISTS (
        SELECT 1
        FROM dbo.SalesCounters c
        WHERE c.StoreId = @StoreId AND c.IsActive = 1
          AND NOT EXISTS (
              SELECT 1 FROM dbo.CounterClosings cc
              WHERE cc.CounterId = c.Id
                AND cc.BusinessDate = @BusinessDate
                AND cc.Status = ''CLOSED''))
        RETURN;

    /* Skip until an SV Config daily amount exists for this store/date. */
    DECLARE @ConfigDayId INT = NULL;
    SELECT TOP 1 @ConfigDayId = d.id
    FROM dbo.sv_config c
    JOIN dbo.sv_config_day d ON d.sv_config_id = c.id
    WHERE c.store_id = @StoreId
      AND c.[year] = YEAR(@BusinessDate)
      AND c.[month] = MONTH(@BusinessDate)
      AND d.[day] = DAY(@BusinessDate);

    IF @ConfigDayId IS NULL
        RETURN;

    /* Fully paid, non-draft, non-deleted, not yet flagged invoices. */
    DECLARE @Eligible TABLE (SaleMasterId INT PRIMARY KEY);
    INSERT INTO @Eligible (SaleMasterId)
    SELECT m.SaleMasterId
    FROM dbo.SalesMaster m
    WHERE m.StoreId = @StoreId
      AND m.BusinessDate = @BusinessDate
      AND ISNULL(m.IsDeleted, 0) = 0
      AND ISNULL(m.IsDraft, 0) = 0
      AND ISNULL(m.IsPaid, 0) = 1
      AND ISNULL(m.IsSvIncluded, 0) = 0;

    IF NOT EXISTS (SELECT 1 FROM @Eligible)
        RETURN;

    UPDATE m
    SET m.IsSvIncluded = 1,
        m.SvConfigDayId = @ConfigDayId,
        m.SvIncludedAt = GETDATE(),
        m.SvIncludedBy = @UserId
    FROM dbo.SalesMaster m
    JOIN @Eligible e ON e.SaleMasterId = m.SaleMasterId;

    /* Snapshot the item group VAT percentage and compute SV VAT per line.
       Effective discount: campaign lines use the POS discount formula
       (DiscountTypeId 1 = percentage, 2 = flat per unit); other lines use the
       allocated discount money already stored in SalesDetails.Discount. */
    ;WITH LineSrc AS (
        SELECT d.SalesDetailsId,
               d.UnitPrice,
               d.Qty,
               d.Discount,
               d.DiscountTypeId,
               d.HasDiscount,
               ISNULL(g.VAT, 0) AS VatPct
        FROM dbo.SalesDetails d
        JOIN @Eligible e ON e.SaleMasterId = d.SalesMasterId
        LEFT JOIN dbo.Items i ON i.Id = d.ItemId
        LEFT JOIN dbo.Groups g ON g.Id = i.GroupId
        WHERE ISNULL(d.IsDeleted, 0) = 0
          AND ISNULL(d.IsSvIncluded, 0) = 0
    ),
    Calc AS (
        SELECT s.SalesDetailsId,
               s.VatPct,
               CASE
                   WHEN (s.UnitPrice * s.Qty - x.DiscMoney) < 0 THEN CAST(0 AS DECIMAL(18,2))
                   ELSE (s.UnitPrice * s.Qty - x.DiscMoney)
               END AS TaxBase
        FROM LineSrc s
        CROSS APPLY (
            SELECT CASE
                WHEN ISNULL(s.HasDiscount, 0) = 1 THEN
                    CASE WHEN ISNULL(s.DiscountTypeId, 0) = 1
                         THEN s.UnitPrice * s.Qty * ISNULL(s.Discount, 0) / 100.0
                         ELSE ISNULL(s.Discount, 0) * s.Qty
                    END
                ELSE ISNULL(s.Discount, 0)
            END AS DiscMoney
        ) x
    )
    UPDATE d
    SET d.IsSvIncluded = 1,
        d.SvPercent = c.VatPct,
        d.SvVatAmount = ROUND(c.TaxBase * c.VatPct / 100.0, 2)
    FROM dbo.SalesDetails d
    JOIN Calc c ON c.SalesDetailsId = d.SalesDetailsId;
END
');

    /* ---------- Hook into auto-close procedure (flag after closing insert) ---------- */
    EXEC(N'
CREATE OR ALTER PROCEDURE dbo.usp_TryAutoCloseCounter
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
               WHERE CounterId = @CounterId AND BusinessDate = @BusinessDate AND Status = ''CLOSED'')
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
              AND a.code IN (''111001'',''111002'')
              AND g.status = ''POSTED''
              AND dbo.fn_BusinessDate(e.created_at) = @BusinessDate
              AND ISNULL(e.source_system,'''') NOT IN (''SALE'',''EXP'',''SPAY'',''PUR'',''REVERSAL''))
            SET @hasTreasury = 1;
    END

    IF ISNULL(@txnCount,0) = 0 AND @hasTreasury = 0
        RETURN 0;

    DECLARE @lockResource NVARCHAR(100) = ''COUNTERCLOSE:'' + CAST(@CounterId AS VARCHAR(10)) + '':'' + CONVERT(VARCHAR(8), @BusinessDate, 112);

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
             @LockMode = ''Exclusive'', @LockOwner = ''Transaction'', @LockTimeout = 15000;

        IF EXISTS (SELECT 1 FROM dbo.CounterClosings
                   WHERE CounterId = @CounterId AND BusinessDate = @BusinessDate AND Status = ''CLOSED'')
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
             ''Auto-closed by system at day end ('' + CAST(@PendingDraftCount AS VARCHAR(10)) + '' draft(s), ''
                + CAST(@UnpostedExpenseCount AS VARCHAR(10)) + '' unposted expense(s)).'',
             NULL, @SystemUserId, GETDATE(), ''CLOSED'',
             @AllIncome, @BankPos, @Mfs, @CashExpense, @SupplierCashOut, 1,
             @OtherCashIn, @OtherCashOut, @ManualCashIn, @ManualCashOut);

        COMMIT TRAN;
        SET @rc = 1;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        SET @rc = 0;
    END CATCH

    /* After the counter close is committed, flag the store day for SV when all
       active counters are closed and an SV Config daily amount exists. */
    IF @rc = 1
    BEGIN
        BEGIN TRY
            EXEC dbo.usp_SvFlagClosedDaySales @storeId, @BusinessDate, @SystemUserId;
        END TRY
        BEGIN CATCH
            /* Never let SV flagging undo a successful auto-close. */
        END CATCH
    END

    RETURN @rc;
END
');

    /* ---------- Sales SV Report route + permissions ---------- */
    IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteId = 2215)
    BEGIN
        SET IDENTITY_INSERT dbo.Routes ON;
        INSERT INTO dbo.Routes (RouteId, RouteName, RoutePath, Icon, SortOrder, IsMenuItem, ParentRouteId, IsActive, MenuTitle)
        VALUES (2215, 'Sales SV Report', '/SalesSvReport', 'receipt_long', 60, 1, 2185, 1, 'Sales SV Report');
        SET IDENTITY_INSERT dbo.Routes OFF;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2215 AND GroupId = 4016)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (4016, 2215);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2215 AND GroupId = 5016)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5016, 2215);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2215 AND GroupId = 5017)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5017, 2215);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2215 AND GroupId = 5018)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5018, 2215);

    COMMIT TRAN;
    PRINT 'SalesSvTracking_DBChanges.sql applied successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@msg, 16, 1);
END CATCH;
GO
