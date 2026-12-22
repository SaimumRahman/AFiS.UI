/* =============================================================================
   AfisClock pre-flight (READ-ONLY)

   Run this on the target database BEFORE deploying the timestamp changes.
   It changes nothing - it only reports whether the database clock agrees with
   the rule the application follows:

     - a timestamp is the exact Bangladesh wall clock (UTC+06:00, no DST)
     - the operational day (06:00 -> 05:59:59) is a separate grouping
     - only the To-Do module stores UTC on purpose

   Expected on the live server:
     1. SYSDATETIMEOFFSET()  ->  +06:00
     2. newest business timestamps within a few minutes/hours of GETDATE()
        (a row set ~6 hours behind means it was written in UTC)
     3. no sysutcdatetime() default outside the Todo* tables
   ============================================================================= */

SET NOCOUNT ON;

PRINT '--- 1. database clock -------------------------------------------------';
SELECT
    SYSDATETIME()       AS SqlNowLocal,
    GETDATE()           AS GetDate,
    GETUTCDATE()        AS GetDateUtc,
    SYSDATETIMEOFFSET() AS SqlNowWithOffset,
    CASE WHEN DATEPART(TZOFFSET, SYSDATETIMEOFFSET()) = 360
         THEN 'OK: +06:00 (Bangladesh)'
         ELSE 'WARNING: the SQL host is not on +06:00 - GETDATE() defaults would store another wall clock'
    END                 AS Verdict;

PRINT '--- 2. newest business timestamps vs the clock ------------------------';
SELECT 'SalesMaster.CreatedDate' AS Where_, MAX(CreatedDate) AS Latest,
       DATEDIFF(MINUTE, MAX(CreatedDate), GETDATE()) AS MinutesBehind
FROM dbo.SalesMaster
UNION ALL
SELECT 'BookingMaster.CreatedDate', MAX(CreatedDate), DATEDIFF(MINUTE, MAX(CreatedDate), GETDATE()) FROM dbo.BookingMaster
UNION ALL
SELECT 'PaymentTransaction.CreatedDate', MAX(CreatedDate), DATEDIFF(MINUTE, MAX(CreatedDate), GETDATE()) FROM dbo.PaymentTransaction
UNION ALL
SELECT 'StockDetail.CreatedAt', MAX(CreatedAt), DATEDIFF(MINUTE, MAX(CreatedAt), GETDATE()) FROM dbo.StockDetail
UNION ALL
SELECT 'DailyExpenses.CreatedDate', MAX(CreatedDate), DATEDIFF(MINUTE, MAX(CreatedDate), GETDATE()) FROM dbo.DailyExpenses
UNION ALL
SELECT 'TransferMaster.CreatedAt', MAX(CreatedAt), DATEDIFF(MINUTE, MAX(CreatedAt), GETDATE()) FROM dbo.TransferMaster
UNION ALL
SELECT 'acc_journal_entry.created_at', MAX(created_at), DATEDIFF(MINUTE, MAX(created_at), GETDATE()) FROM dbo.acc_journal_entry
UNION ALL
SELECT 'AuditLog.ChangedAt', MAX(ChangedAt), DATEDIFF(MINUTE, MAX(ChangedAt), GETDATE()) FROM dbo.AuditLog;
/* MinutesBehind of roughly 360 (6 h) on a table written today means the rows
   were stored in UTC; 0 means the table follows the local clock. */

PRINT '--- 3. UTC defaults (should only be the To-Do columns) ----------------';
SELECT OBJECT_NAME(c.object_id) AS TableName, c.name AS ColumnName, d.definition
FROM sys.default_constraints d
JOIN sys.columns c ON c.object_id = d.parent_object_id AND c.column_id = d.parent_column_id
WHERE d.definition LIKE '%GETUTCDATE%'
   OR d.definition LIKE '%SYSUTCDATETIME%'
   OR d.definition LIKE '%SYSDATETIMEOFFSET%'
ORDER BY 1, 2;

PRINT '--- 4. business-day function -----------------------------------------';
SELECT dbo.fn_BusinessDate('2026-12-20T00:23:00') AS BeforeSixAm,   -- previous day
       dbo.fn_BusinessDate('2026-12-20T06:00:00') AS AtSixAm,        -- new day
       dbo.fn_BusinessDate('2026-12-20T16:23:00') AS Afternoon;      -- same day
