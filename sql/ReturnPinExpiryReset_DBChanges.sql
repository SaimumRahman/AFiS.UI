-- ============================================================================
-- Return/Exchange PIN: expiry by store ExchangeDay + admin reset
--   * SaleReturnPin.ExpiresAt  PIN validity window (end of invoice date + ExchangeDay days)
--   * SaleReturnPin.IsReset    the current PIN was set by an admin reset (valid 24 hours)
--   * SaleReturnPin.ResetBy/ResetAt  who reset it and when
--   * dbo.Actions RESET_PIN    action key for viewing/resetting the PIN on CustomerSalesReport
-- Idempotent: safe to run more than once.
-- ============================================================================
SET NOCOUNT ON;

-- Batch 1: add the columns (separate batch so later statements can reference them).
IF COL_LENGTH('dbo.SaleReturnPin', 'ExpiresAt') IS NULL
    ALTER TABLE dbo.SaleReturnPin ADD ExpiresAt DATETIME2 NULL;

IF COL_LENGTH('dbo.SaleReturnPin', 'IsReset') IS NULL
    ALTER TABLE dbo.SaleReturnPin ADD IsReset BIT NOT NULL CONSTRAINT DF_SaleReturnPin_IsReset DEFAULT (0);

IF COL_LENGTH('dbo.SaleReturnPin', 'ResetBy') IS NULL
    ALTER TABLE dbo.SaleReturnPin ADD ResetBy INT NULL;

IF COL_LENGTH('dbo.SaleReturnPin', 'ResetAt') IS NULL
    ALTER TABLE dbo.SaleReturnPin ADD ResetAt DATETIME2 NULL;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Backfill the expiry of every existing PIN: 23:59:59 on (invoice date + store
-- ExchangeDay days) - the same day-based window the POS exchange check uses.
UPDATE p
SET ExpiresAt = DATEADD(SECOND, -1,
                    DATEADD(DAY, ISNULL(s.ExchangeDay, 0) + 1, CAST(CAST(sm.CreatedDate AS DATE) AS DATETIME2)))
FROM dbo.SaleReturnPin p
JOIN dbo.SalesMaster sm ON sm.SaleMasterId = p.SaleMasterId
LEFT JOIN dbo.Stores s ON s.Id = sm.StoreId
WHERE p.ExpiresAt IS NULL;

-- Any orphan row (no matching sale) falls back to end of its generation day.
UPDATE dbo.SaleReturnPin
SET ExpiresAt = DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(CAST(GeneratedAt AS DATE) AS DATETIME2)))
WHERE ExpiresAt IS NULL;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.SaleReturnPin')
           AND name = 'ExpiresAt' AND is_nullable = 1)
    ALTER TABLE dbo.SaleReturnPin ALTER COLUMN ExpiresAt DATETIME2 NOT NULL;

-- New action key: view + reset the Return/Exchange PIN on the Customer-wise Sales Report.
IF NOT EXISTS (SELECT 1 FROM dbo.Actions WHERE ActionKey = 'RESET_PIN')
    INSERT INTO dbo.Actions (ActionKey, Description)
    VALUES ('RESET_PIN', 'View and reset an invoice Return/Exchange PIN');

COMMIT TRANSACTION;

-- Report
SELECT 'SaleReturnPin rows' AS Item, COUNT(*) AS Cnt FROM dbo.SaleReturnPin
UNION ALL SELECT 'SaleReturnPin expired', COUNT(*) FROM dbo.SaleReturnPin WHERE ExpiresAt <= SYSDATETIME()
UNION ALL SELECT 'Actions RESET_PIN', COUNT(*) FROM dbo.Actions WHERE ActionKey = 'RESET_PIN';
