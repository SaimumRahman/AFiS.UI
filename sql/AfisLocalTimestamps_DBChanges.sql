/* ============================================================================
   AFiS ERP  |  Accounting timestamps on the local clock
   File     : AfisLocalTimestamps_DBChanges.sql
   Target   : AFiSDB (SQL Server)

   PROBLEM
     Two clocks were mixed in the same database:
       - most business tables default their timestamps to GETDATE()  -> local (Asia/Dhaka)
       - the accounting tables default to SYSUTCDATETIME()           -> UTC, 6 hours behind
     so a post made at 17:18 local was stored as 11:18, and anything posted
     between 00:00 and 05:59 landed on the previous calendar date.
     (Verified: SalesMaster.CreatedDate 17:18:42 vs acc_journal_entry 11:18:42
      for invoice INV-BTB-2612-0004.)

   WHAT THIS DOES
     1. Shifts the existing UTC values of the affected columns by +6 hours so
        history reads correctly.
     2. Changes those column defaults to GETDATE() (and the posting proc's
        posted_at) so every new post is stamped with the exact local time.
     3. Leaves the operational day alone: entry_date / BusinessDate columns
        and dbo.fn_BusinessDate (06:00 -> 05:59:59) already group the day
        correctly. This script never shifts a clock, it only fixes timestamps.

   IDEMPOTENT: the whole block runs only while acc_journal_entry.created_at
   still defaults to SYSUTCDATETIME(). Re-running it after it succeeded does
   nothing (so timestamps can never be shifted twice).

   NOTE ON TRIGGERS: acc_trg_journal_entry_guard and acc_trg_account_guard
   reject any UPDATE of a posted row. They are disabled for the duration of
   the backfill and re-enabled in the same transaction; the audit triggers
   stay enabled and record the shift. A post-check asserts every trigger is
   enabled again.
   ============================================================================ */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF EXISTS (
        SELECT 1
        FROM sys.default_constraints dc
        JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
        WHERE dc.parent_object_id = OBJECT_ID('dbo.acc_journal_entry')
          AND c.name = 'created_at'
          AND LOWER(dc.definition) LIKE '%sysutcdatetime%')
BEGIN
    PRINT '--- Before ---';
    SELECT TOP (3) entry_id, created_at, posted_at
    FROM dbo.acc_journal_entry ORDER BY entry_id DESC;

    BEGIN TRANSACTION;

    /* 1. Guard triggers make posted journal rows immutable - suspend just those. */
    DECLARE @guards TABLE (Tbl sysname, Trg sysname);
    INSERT INTO @guards (Tbl, Trg)
    SELECT OBJECT_NAME(tr.parent_id), tr.name
    FROM sys.triggers tr
    WHERE tr.name IN (N'acc_trg_journal_entry_guard', N'acc_trg_account_guard')
      AND tr.is_disabled = 0;

    DECLARE @guardSql nvarchar(max) = N'';
    SELECT @guardSql = @guardSql
        + N'DISABLE TRIGGER ' + QUOTENAME(Trg) + N' ON dbo.' + QUOTENAME(Tbl) + N';' + CHAR(13)
    FROM @guards;
    EXEC sp_executesql @guardSql;

    /* 2. Shift the historical UTC values to local time (+06:00). */
    UPDATE dbo.acc_journal_entry
       SET created_at = DATEADD(HOUR, 6, created_at),
           posted_at  = CASE WHEN posted_at IS NULL THEN NULL ELSE DATEADD(HOUR, 6, posted_at) END;

    UPDATE dbo.acc_audit_log SET changed_at = DATEADD(HOUR, 6, changed_at);
    UPDATE dbo.acc_account   SET created_at = DATEADD(HOUR, 6, created_at);
    UPDATE dbo.acc_company   SET created_at = DATEADD(HOUR, 6, created_at);
    UPDATE dbo.acc_party     SET created_at = DATEADD(HOUR, 6, created_at);
    UPDATE dbo.AuditLog      SET ChangedAt  = DATEADD(HOUR, 6, ChangedAt);

    /* 3. Restore the guards. */
    DECLARE @unguardSql nvarchar(max) = N'';
    SELECT @unguardSql = @unguardSql
        + N'ENABLE TRIGGER ' + QUOTENAME(Trg) + N' ON dbo.' + QUOTENAME(Tbl) + N';' + CHAR(13)
    FROM @guards;
    EXEC sp_executesql @unguardSql;

    /* 4. Defaults -> local clock, for every accounting/audit timestamp still on UTC. */
    DECLARE @defaultSql nvarchar(max) = N'';
    SELECT @defaultSql = @defaultSql
        + N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(dc.parent_object_id)) + N'.' + QUOTENAME(OBJECT_NAME(dc.parent_object_id))
        + N' DROP CONSTRAINT ' + QUOTENAME(dc.name) + N';' + CHAR(13)
        + N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(dc.parent_object_id)) + N'.' + QUOTENAME(OBJECT_NAME(dc.parent_object_id))
        + N' ADD CONSTRAINT ' + QUOTENAME(dc.name) + N' DEFAULT (GETDATE()) FOR ' + QUOTENAME(c.name) + N';' + CHAR(13)
    FROM sys.default_constraints dc
    JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE LOWER(dc.definition) LIKE '%sysutcdatetime%'
      AND OBJECT_NAME(dc.parent_object_id) IN
          ('acc_account', 'acc_audit_log', 'acc_company', 'acc_journal_entry', 'acc_party', 'AuditLog');
    EXEC sp_executesql @defaultSql;

    /* 5. The posting proc stamps posted_at itself - same local clock. */
    EXEC sp_executesql N'
ALTER PROCEDURE dbo.acc_usp_entry_post
    @entry_id  bigint,
    @posted_by nvarchar(50)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @company smallint, @vt smallint, @fy smallint, @br smallint, @status varchar(10),
            @cnt int, @dr decimal(18,2), @cr decimal(18,2), @no int, @m nvarchar(400);

    BEGIN TRAN;

    SELECT @company = company_id, @vt = voucher_type_id, @fy = fiscal_year_id, @br = branch_id, @status = status
    FROM dbo.acc_journal_entry WITH (UPDLOCK, ROWLOCK)
    WHERE entry_id = @entry_id;
    IF @status IS NULL    BEGIN SET @m = CONCAT(N''Entry '', @entry_id, N'' not found''); THROW 51045, @m, 1; END;
    IF @status <> ''DRAFT'' BEGIN SET @m = CONCAT(N''Entry '', @entry_id, N'' is already '', @status); THROW 51046, @m, 1; END;

    SELECT @cnt = COUNT(*), @dr = ISNULL(SUM(debit), 0), @cr = ISNULL(SUM(credit), 0)
    FROM dbo.acc_journal_line WHERE entry_id = @entry_id;
    IF @cnt < 2    BEGIN SET @m = CONCAT(N''Entry '', @entry_id, N'' needs at least 2 lines''); THROW 51047, @m, 1; END;
    IF @dr <> @cr  BEGIN SET @m = CONCAT(N''Entry '', @entry_id, N'' unbalanced: Dr '', @dr, N'' vs Cr '', @cr); THROW 51048, @m, 1; END;

    EXEC dbo.acc_usp_voucher_next @company, @vt, @fy, @br, @no OUTPUT;

    UPDATE dbo.acc_journal_entry
       SET status = ''POSTED'', voucher_no = @no, posted_by = @posted_by, posted_at = GETDATE()
     WHERE entry_id = @entry_id;

    COMMIT;
END;';

    COMMIT TRANSACTION;

    PRINT '--- After ---';
    SELECT TOP (3) entry_id, created_at, posted_at
    FROM dbo.acc_journal_entry ORDER BY entry_id DESC;
END
ELSE
BEGIN
    PRINT 'Accounting timestamps already run on the local clock - nothing to do.';
END
GO

/* Post-check: every trigger (guards included) must be enabled again. */
IF EXISTS (SELECT 1 FROM sys.triggers WHERE is_disabled = 1 AND is_ms_shipped = 0)
BEGIN
    SELECT name AS StillDisabledTrigger FROM sys.triggers WHERE is_disabled = 1 AND is_ms_shipped = 0;
    THROW 51099, N'A trigger is still disabled after the migration.', 1;
END
GO
