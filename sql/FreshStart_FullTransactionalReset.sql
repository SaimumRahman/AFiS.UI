-- ============================================================================
--  AFiS ERP  |  FRESH START — remove ALL transactional data
--  File     : FreshStart_FullTransactionalReset.sql
--  Target   : AFiSDb (SQL Server, the database used by the Business API + Auth)
--  Replaces : FreshStart_DBCleanup.sql (2026-09-30, v2)
--
--  WHY A NEW SCRIPT
--    The v2 script was written before Bookings, Counter Closing, To-Do, SMS,
--    Audit Log, Treasury, invoice numbering and the AccBranchLoan tables
--    existed. It simply did not know about them, so a "fresh start" left sales
--    bookings, counter closings, treasury loans, audit rows and To-Do tasks
--    behind. It also hard-coded a table list, which silently rots.
--
--  HOW THIS ONE WORKS (and why it cannot miss a table)
--    Instead of a hard-coded DELETE list, this script asks SQL Server for the
--    actual table list (sys.tables) and removes every table that is NOT on the
--    PRESERVE list below. Anything added to the database later is therefore
--    purged by default — which is the safe default for "fresh start".
--
--    A table you have never heard of being purged is a real risk, so the
--    script runs in DRY-RUN mode by default: it prints exactly what it would
--    delete, with row counts, and touches nothing. Set @Execute = 1 to run it.
--    READ THAT LIST ONCE before you set @Execute = 1.
--
--  PRESERVED — configuration, security and master data
--    Company, Stores, StoreAccounts, SalesCounters (counter setup),
--    Employees, Designations, Shifts,
--    core_users, core_Role, core_GroupMember, core_GroupPermission,
--    UserGroups, GroupsRole, UserAuthDetails,
--    AspNetRoles, AspNetUserRoles, AspNetUserClaims, AspNetUserLogins,
--    Routes, Actions, GroupRoutePermissions, GroupActionPermissions,
--    FinancialAccounts, FinancialAccountTypes, MFSTypes, Banks,
--    acc_company, acc_branch, acc_account, acc_account_party_type,
--    acc_voucher_type, acc_fiscal_year, acc_fiscal_period, acc_party,
--    acc_legacy_ledger_map, acc_erp_billtype_map, acc_erp_pay_method_map,
--    Groups, SubGroups, Designs, Sizes, Colors, ItemBrand, ItemOrigin,
--    MesurementUnits, ItemFeatures, MembershipType, DiscountType,
--    CouponType, BarcodeTemplate, BillTypes, TransactionType,
--    RequisitionStatus, RequisitionType, TransferType,
--    SmsSettings, SmsTemplates,
--    Items, Barcodes, ItemCatalogue, ItemWiseFeature, ItemImages,
--    BarcodePrintConfig(s),                 (toggle: @ClearProductMaster)
--    CustomerDetails, Customers, CustomerCompany, Suppliers,
--                                           (toggle: @ClearPartyMaster)
--    DiscountManager, DiscountManagerDetails, Coupons, CouponItems,
--    CouponCustomerBind                     (toggle: @ClearCampaigns)
--    __EFMigrationsHistory (Auth API schema version - never purge this)
--
--  PURGED — everything else, notably
--    SalesMaster, SalesDetails, PaymentTransaction,
--    BookingMaster, BookingDetail,
--    Purchases, PurchaseItems, PurchaseReturns, PurchaseReturnItems,
--    PurchaseDrafts, PurchaseDraftItems, PurchaseOrders, PurchaseOrderItems,
--    StockMaster, StockDetail, TransferMaster, TransferDetail,
--    InvRequisitionMaster, InvRequisitionDetail,
--    DailyExpenses, SupplierPayments, SupplierPaymentDetails/_Lines,
--    CounterClosings, CounterCashMovements,
--    CouponUsageLog, SmsLog,
--    TodoTask*, TodoDeletedTask*, TodoActivityLog, TodoTaskRead,
--    AuditLog, PermissionAuditLog, acc_audit_log,
--    acc_journal_entry, acc_journal_line, acc_voucher_sequence,
--    AccBranchLoan, AccBranchLoanRepayment, AccCashSwap, AccSettlement,
--    InvoiceNumberSequence, BatchNoSeq,
--    core_refreshtoken (everyone is signed out),
--  KEPT AS-IS (infrastructure)
--    The whole [Hangfire] schema. Its tables are named Schema / Server / List /
--    Set / Hash, and deleting them makes Hangfire decide the schema was never
--    installed. Old job history there is harmless.
--
--  NOT COVERED — the Approval module lives in a SEPARATE database called
--    [Parcel] (ApprovalWorkflows, ApprovalLevels, ApprovalLevelApprovers,
--    PendingApprovals — see ApprovalLevelApproversRepo.cs). Nothing here
--    touches another database. Clear that one separately if you want it
--    empty too.
--
--  ⚠  TAKE A FULL BACKUP FIRST.  This deletes rows permanently.
--     BACKUP DATABASE AFiSDb TO DISK = 'D:\Backup\AFiSDb_before_freshstart.bak'
--         WITH COMPRESSION, INIT;
--
--  USAGE
--    1. Read the dry-run output.
--    2. Set the toggles / @Execute below.
--    3. Run the whole script in SSMS. Read the verification output at the end.
--    4. Recycle both IIS app pools and hard-reload the browser (Ctrl+F5).
-- ============================================================================

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_WARNINGS ON;
SET QUOTED_IDENTIFIER ON;

-- ============================================================================
--  0. CONFIGURATION  <-- the only part you edit
-- ============================================================================

DECLARE @Execute            bit = 0;   -- 0 = DRY RUN (print only), 1 = DO IT
DECLARE @ClearProductMaster bit = 0;   -- 1 = also delete Items / Barcodes / catalogue
DECLARE @ClearPartyMaster   bit = 0;   -- 1 = also delete Customers / Suppliers
DECLARE @ClearCampaigns      bit = 0;  -- 1 = also delete discount campaigns / coupons
DECLARE @AllowAnyDatabase    bit = 0;  -- 1 = do not require an AFiS database name

-- ============================================================================
--  1. PREFLIGHT
-- ============================================================================

PRINT '====================================================================';
PRINT '  AFiS ERP - FRESH START (transactional reset)';
PRINT '====================================================================';
PRINT '  Server      : ' + CONVERT(nvarchar(200), SERVERPROPERTY('ServerName'));
PRINT '  Database    : ' + DB_NAME();
PRINT '  Login       : ' + SUSER_SNAME();
PRINT '  Started     : ' + CONVERT(nvarchar(30), SYSDATETIME(), 120);
PRINT '  Mode        : ' + CASE WHEN @Execute = 1 THEN 'EXECUTE' ELSE 'DRY RUN (nothing will change)' END;
PRINT '  Product mst : ' + CASE WHEN @ClearProductMaster = 1 THEN 'DELETE' ELSE 'KEEP' END;
PRINT '  Party mst   : ' + CASE WHEN @ClearPartyMaster = 1 THEN 'DELETE' ELSE 'KEEP' END;
PRINT '  Campaigns   : ' + CASE WHEN @ClearCampaigns = 1 THEN 'DELETE' ELSE 'KEEP' END;
PRINT '';

IF @AllowAnyDatabase = 0
   AND DB_NAME() NOT LIKE 'AFiS%'
BEGIN
    RAISERROR(N'This does not look like an AFiS database (name must start with "AFiS"). Nothing was changed. Set @AllowAnyDatabase = 1 to override.', 16, 1);
    RETURN;
END

-- ============================================================================
--  2. PRESERVE LIST
--     Everything named here survives. Everything else is transactional.
--     Names that do not exist in this database are harmless.
-- ============================================================================

IF OBJECT_ID('tempdb..#Keep') IS NOT NULL DROP TABLE #Keep;
CREATE TABLE #Keep (TableName sysname COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY);

INSERT INTO #Keep (TableName) VALUES
    -- Company / branch / POS setup -------------------------------------------
    ('Company'),
    ('Stores'),
    ('StoreAccounts'),          -- store <-> financial account mapping (config)
    ('SalesCounters'),          -- POS counter definitions (config)
    ('Employees'),
    ('Designations'),
    ('Shifts'),

    -- Security & navigation ---------------------------------------------------
    ('core_users'),
    ('core_Role'),
    ('core_GroupMember'),
    ('core_GroupPermission'),
    ('UserGroups'),
    ('GroupsRole'),
    ('UserAuthDetails'),
    ('AspNetRoles'),
    ('AspNetUserRoles'),
    ('AspNetUserClaims'),
    ('AspNetUserLogins'),
    ('Routes'),
    ('Actions'),
    ('GroupRoutePermissions'),
    ('GroupActionPermissions'),

    -- Financial accounts / payment methods ------------------------------------
    ('FinancialAccounts'),
    ('FinancialAccountTypes'),
    ('MFSTypes'),
    ('Banks'),

    -- Accounting configuration ------------------------------------------------
    ('acc_company'),
    ('acc_branch'),
    ('acc_account'),
    ('acc_account_party_type'),
    ('acc_voucher_type'),
    ('acc_fiscal_year'),
    ('acc_fiscal_period'),
    ('acc_party'),
    ('acc_legacy_ledger_map'),
    ('acc_erp_billtype_map'),
    ('acc_erp_pay_method_map'),

    -- Product classification --------------------------------------------------
    ('Groups'),
    ('SubGroups'),
    ('Designs'),
    ('Sizes'),
    ('Colors'),
    ('ItemBrand'),
    ('ItemOrigin'),
    ('MesurementUnits'),
    ('ItemFeatures'),           -- feature definitions, not per-item values
    ('MembershipType'),
    ('DiscountType'),
    ('CouponType'),
    ('BarcodeTemplate'),
    ('BillTypes'),
    ('TransactionType'),
    ('RequisitionStatus'),
    ('RequisitionType'),
    ('TransferType'),

    -- Messaging configuration -------------------------------------------------
    ('SmsSettings'),
    ('SmsTemplates'),

    -- EF Core migration history (Auth server). Deleting this would make the
    -- Auth API believe no migration has ever run and try to re-create tables.
    ('__EFMigrationsHistory');

-- Hangfire: the whole [Hangfire] schema is left alone (see the purge filter in
-- section 3). Its infrastructure tables are named Schema / Server / List / Set /
-- Hash, and deleting them makes Hangfire believe the schema was never installed.

-- Optional keeps -------------------------------------------------------------
IF @ClearProductMaster = 0
    INSERT INTO #Keep (TableName) VALUES
        ('Items'), ('Barcodes'), ('ItemCatalogue'),
        ('ItemWiseFeature'), ('ItemImages'),
        -- both spellings exist in the code base (BarcodePrintConfigRepo
        -- deletes from the plural table); keep whichever is present.
        ('BarcodePrintConfig'), ('BarcodePrintConfigs');

IF @ClearPartyMaster = 0
    INSERT INTO #Keep (TableName) VALUES
        ('CustomerDetails'), ('Customers'), ('CustomerCompany'), ('Suppliers');

IF @ClearCampaigns = 0
    INSERT INTO #Keep (TableName) VALUES
        ('DiscountManager'), ('DiscountManagerDetails'),
        ('Coupons'), ('CouponItems'), ('CouponCustomerBind');

-- ============================================================================
--  3. BUILD THE PURGE LIST
-- ============================================================================

IF OBJECT_ID('tempdb..#Purge') IS NOT NULL DROP TABLE #Purge;
CREATE TABLE #Purge
(
    ObjectId   int          NOT NULL PRIMARY KEY,
    SchemaName sysname      NOT NULL,
    TableName  sysname      NOT NULL,
    RowsInTable bigint       NULL,
    HasIdentity bit         NOT NULL
);

INSERT INTO #Purge (ObjectId, SchemaName, TableName, RowsInTable, HasIdentity)
SELECT  t.object_id,
        s.name,
        t.name,
        ISNULL(ps.RowsInTable, 0),
        CASE WHEN ic.ObjectId IS NULL THEN 0 ELSE 1 END
FROM    sys.tables t
JOIN    sys.schemas s ON s.schema_id = t.schema_id
OUTER APPLY (
            SELECT SUM(p.rows) AS RowsInTable
            FROM   sys.partitions p
            WHERE  p.object_id = t.object_id AND p.index_id IN (0, 1)
        ) ps
OUTER APPLY (
            SELECT TOP (1) c.object_id AS ObjectId
            FROM   sys.identity_columns c
            WHERE  c.object_id = t.object_id
        ) ic
WHERE   t.is_ms_shipped = 0
  AND   t.temporal_type <> 2                       -- never delete history tables directly
  AND   s.name <> 'Hangfire'                       -- Hangfire scheduler infrastructure
  AND   NOT EXISTS (SELECT 1 FROM #Keep k WHERE k.TableName = t.name);

DECLARE @PurgeCount int = (SELECT COUNT(*) FROM #Purge);
DECLARE @PurgeRows  bigint = (SELECT ISNULL(SUM(RowsInTable), 0) FROM #Purge);

PRINT '';
PRINT '--------------------------------------------------------------------';
PRINT '  TABLES TO PURGE : ' + CAST(@PurgeCount AS nvarchar(10));
PRINT '  ROWS TO DELETE  : ' + CAST(@PurgeRows  AS nvarchar(20));
PRINT '--------------------------------------------------------------------';

SELECT  SchemaName + '.' + TableName  AS [Table],
        RowsInTable                   AS [Rows],
        CASE HasIdentity WHEN 1 THEN 'yes' ELSE '' END AS [Identity]
FROM    #Purge
WHERE   RowsInTable > 0
ORDER BY RowsInTable DESC, TableName;

PRINT '';
PRINT '  Tables with 0 rows are skipped from the list above but are still reset.';
PRINT '';

IF @Execute = 0
BEGIN
    PRINT '====================================================================';
    PRINT '  DRY RUN - nothing was changed.';
    PRINT '  Review the list above, then set @Execute = 1 and run again.';
    PRINT '====================================================================';
    RETURN;
END

-- ============================================================================
--  4. SUSPEND FOREIGN KEYS AND THE JOURNAL DELETE GUARD
--     (FULLY RESTORED IN SECTION 8 / 9)
-- ============================================================================

IF OBJECT_ID('tempdb..#Fk') IS NOT NULL DROP TABLE #Fk;
CREATE TABLE #Fk (SchemaName sysname, TableName sysname, ConstraintName sysname);

INSERT INTO #Fk (SchemaName, TableName, ConstraintName)
SELECT s.name, t.name, fk.name
FROM   sys.foreign_keys fk
JOIN   sys.tables  t ON t.object_id = fk.parent_object_id
JOIN   sys.schemas s ON s.schema_id = t.schema_id;

DECLARE @fk nvarchar(max) = N'';
SELECT @fk = @fk + N'ALTER TABLE ' + QUOTENAME(SchemaName) + N'.' + QUOTENAME(TableName)
           + N' NOCHECK CONSTRAINT ' + QUOTENAME(ConstraintName) + N';' + CHAR(13)
FROM   #Fk;
IF LEN(@fk) > 0 EXEC sp_executesql @fk;
DECLARE @FkCount int = (SELECT COUNT(*) FROM #Fk);
PRINT 'Foreign key checks suspended (' + CAST(@FkCount AS nvarchar(10)) + ' constraints).';

-- acc_trg/journal guard triggers refuse to delete POSTED / REVERSED entries
-- (THROW 51010). They exist under different names in different installs, so
-- every trigger on these two tables is suspended here and restored in section 9.
IF OBJECT_ID('tempdb..#Trg') IS NOT NULL DROP TABLE #Trg;
CREATE TABLE #Trg (SchemaName sysname, TableName sysname, TriggerName sysname);

INSERT INTO #Trg (SchemaName, TableName, TriggerName)
SELECT s.name, t.name, tr.name
FROM   sys.triggers tr
JOIN   sys.tables  t ON t.object_id = tr.parent_id
JOIN   sys.schemas s ON s.schema_id = t.schema_id
WHERE  tr.is_ms_shipped = 0
  AND  t.name IN ('acc_journal_entry', 'acc_journal_line', 'acc_voucher_sequence');

IF EXISTS (SELECT 1 FROM #Trg)
BEGIN
    DECLARE @trg nvarchar(max) = N'';
    SELECT @trg = @trg + N'DISABLE TRIGGER ' + QUOTENAME(TriggerName)
               + N' ON ' + QUOTENAME(SchemaName) + N'.' + QUOTENAME(TableName) + N';' + CHAR(13)
    FROM   #Trg;
    EXEC sp_executesql @trg;
    DECLARE @TrgCount int = (SELECT COUNT(*) FROM #Trg);
    PRINT 'Journal guard/audit triggers suspended (' + CAST(@TrgCount AS nvarchar(10)) + ').';
END

-- ============================================================================
--  5. PURGE
-- ============================================================================

DECLARE @deleteSql nvarchar(max) = N'';
SELECT @deleteSql = @deleteSql
       + N'DELETE FROM ' + QUOTENAME(SchemaName) + N'.' + QUOTENAME(TableName) + N';' + CHAR(13)
FROM   #Purge;

BEGIN TRY
    BEGIN TRANSACTION;

        EXEC sp_executesql @deleteSql;

        -- Audit triggers on SalesMaster/Purchases/Stock/... fired during the
        -- purge and re-populated the log tables, so clear logs a second time.
        -- (These tables were already emptied above; this pass removes the rows
        -- the audit triggers wrote while the purge was running.)
        SET @deleteSql = N'';
        SELECT @deleteSql = @deleteSql
               + N'DELETE FROM ' + QUOTENAME(SchemaName) + N'.' + QUOTENAME(TableName) + N';' + CHAR(13)
        FROM   #Purge
        WHERE  TableName IN ('AuditLog', 'PermissionAuditLog', 'acc_audit_log',
                             'SmsLog', 'TodoActivityLog', 'TodoTaskEditLog');

        IF LEN(@deleteSql) > 0 EXEC sp_executesql @deleteSql;

    COMMIT TRANSACTION;
    PRINT '';
    PRINT 'PURGE COMMITTED.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    PRINT '';
    PRINT '*** PURGE FAILED AND WAS ROLLED BACK ***';
    PRINT '    Error ' + CAST(ERROR_NUMBER() AS nvarchar(20)) + ': ' + ERROR_MESSAGE();
    PRINT '    Line '  + CAST(ERROR_LINE()   AS nvarchar(20));
    PRINT '    Nothing was deleted. Foreign keys/triggers are restored in section 8/9.';
    -- fall through so the restore sections still run
END CATCH

-- ============================================================================
--  6. RESEED IDENTITIES ON THE PURGED TABLES
-- ============================================================================

DECLARE @ident nvarchar(max) = N'';
SELECT @ident = @ident
       + N'DBCC CHECKIDENT (''' + REPLACE(QUOTENAME(SchemaName) + N'.' + QUOTENAME(TableName), '''', '''''') + N''', RESEED, 0) WITH NO_INFOMSGS;' + CHAR(13)
FROM   #Purge
WHERE  HasIdentity = 1;

IF LEN(@ident) > 0
BEGIN
    EXEC sp_executesql @ident;
    DECLARE @IdentCount int = (SELECT COUNT(*) FROM #Purge WHERE HasIdentity = 1);
    PRINT 'Identity columns reseeded on ' + CAST(@IdentCount AS nvarchar(10)) + ' tables.';
END

-- ============================================================================
--  7. RESET TRANSACTIONAL SEQUENCES
--       (SQ_DesignCode / SQ_GroupCode / SQ_SubGroupCode back the PRESERVED
--        Groups/SubGroups/Designs master, so they are deliberately untouched.)
-- ============================================================================

IF EXISTS (SELECT 1 FROM sys.sequences WHERE name = 'ProductSerialSequence')
    ALTER SEQUENCE dbo.ProductSerialSequence RESTART WITH 1;
IF EXISTS (SELECT 1 FROM sys.sequences WHERE name = 'RequisitionSequence')
    ALTER SEQUENCE dbo.RequisitionSequence RESTART WITH 1;
PRINT 'Transactional sequences reset.';

-- ============================================================================
--  8. RE-ENABLE FOREIGN KEYS
--       WITH CHECK where the data still validates; NOCHECK + warning otherwise
--       (a pre-existing orphan in PRESERVED data would otherwise abort here).
-- ============================================================================

DECLARE @fkName sysname, @fkTable sysname, @fkSchema sysname, @fkCmd nvarchar(max);
DECLARE fkCur CURSOR LOCAL FAST_FORWARD FOR
    SELECT SchemaName, TableName, ConstraintName FROM #Fk;
OPEN fkCur;
FETCH NEXT FROM fkCur INTO @fkSchema, @fkTable, @fkName;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @fkCmd = N'ALTER TABLE ' + QUOTENAME(@fkSchema) + N'.' + QUOTENAME(@fkTable)
               + N' WITH CHECK CHECK CONSTRAINT ' + QUOTENAME(@fkName) + N';';
    BEGIN TRY
        EXEC sp_executesql @fkCmd;
    END TRY
    BEGIN CATCH
        PRINT '  ! Could not re-validate ' + @fkName + ' (left NOCHECK): ' + ERROR_MESSAGE();
        SET @fkCmd = N'ALTER TABLE ' + QUOTENAME(@fkSchema) + N'.' + QUOTENAME(@fkTable)
                   + N' NOCHECK CONSTRAINT ' + QUOTENAME(@fkName) + N';';
        EXEC sp_executesql @fkCmd;
    END CATCH
    FETCH NEXT FROM fkCur INTO @fkSchema, @fkTable, @fkName;
END
CLOSE fkCur;
DEALLOCATE fkCur;
PRINT 'Foreign keys restored.';

-- ============================================================================
--  9. RESTORE THE JOURNAL GUARD / AUDIT TRIGGERS (must stay ON)
-- ============================================================================

IF EXISTS (SELECT 1 FROM #Trg)
BEGIN
    DECLARE @trgOn nvarchar(max) = N'';
    SELECT @trgOn = @trgOn + N'ENABLE TRIGGER ' + QUOTENAME(TriggerName)
                + N' ON ' + QUOTENAME(SchemaName) + N'.' + QUOTENAME(TableName) + N';' + CHAR(13)
    FROM   #Trg;
    EXEC sp_executesql @trgOn;
    PRINT 'Journal guard/audit triggers restored.';
END

-- ============================================================================
-- 10. VERIFICATION
-- ============================================================================

PRINT '';
PRINT '====================================================================';
PRINT '  PRESERVED (must be unchanged)';
PRINT '====================================================================';
SELECT  t.name AS [Table],
        SUM(p.rows) AS [Rows]
FROM    #Keep k
JOIN    sys.tables t ON t.name = k.TableName
JOIN    sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0,1)
GROUP BY t.name
ORDER BY t.name;

PRINT '';
PRINT '====================================================================';
PRINT '  PURGED - any table still listed here has rows left';
PRINT '====================================================================';
SELECT  p.SchemaName + '.' + p.TableName AS [Table],
        (SELECT SUM(pp.rows)
         FROM   sys.partitions pp
         WHERE  pp.object_id = p.ObjectId AND pp.index_id IN (0,1)) AS [RowsLeft]
FROM    #Purge p
WHERE   ISNULL((SELECT SUM(pp.rows)
                FROM   sys.partitions pp
                WHERE  pp.object_id = p.ObjectId AND pp.index_id IN (0,1)), 0) > 0
ORDER BY [RowsLeft] DESC;

IF NOT EXISTS (
    SELECT 1 FROM #Purge p
    WHERE  ISNULL((SELECT SUM(pp.rows) FROM sys.partitions pp
                   WHERE pp.object_id = p.ObjectId AND pp.index_id IN (0,1)), 0) > 0)
    PRINT '  OK - every transactional table is empty.';

PRINT '';
PRINT '  Triggers on acc_journal_entry / acc_journal_line (must be is_disabled = 0):';
SELECT tr.name AS [Trigger], OBJECT_NAME(tr.parent_id) AS [Table], tr.is_disabled AS [IsDisabled]
FROM   sys.triggers tr
WHERE  OBJECT_NAME(tr.parent_id) IN ('acc_journal_entry', 'acc_journal_line')
ORDER BY tr.name;

PRINT '';
PRINT '  Untrusted foreign keys (should be empty):';
SELECT fk.name AS [UntrustedFK], OBJECT_NAME(fk.parent_object_id) AS [Table]
FROM   sys.foreign_keys fk
WHERE  fk.is_not_trusted = 1 AND fk.is_disabled = 0
ORDER BY fk.name;

PRINT '';
PRINT '====================================================================';
PRINT '  DONE. Next: recycle the Business API, Auth API and UI app pools,';
PRINT '        then hard-reload the browser (Ctrl+F5).';
PRINT '====================================================================';

DROP TABLE #Keep, #Purge, #Fk, #Trg;
GO
