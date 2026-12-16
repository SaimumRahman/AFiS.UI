-- =============================================================================
-- POS payment popup: persist cash tendered / change returned
-- -----------------------------------------------------------------------------
-- The redesigned payment popup lets the cashier take more cash than the
-- remaining amount; the excess is returned to the customer. Only the applied
-- amount is stored as a payment row (so the sale and its GL voucher stay
-- balanced), while the tendered and returned figures are kept on the invoice
-- so the printed receipt can show "Cash Tendered" / "Balance (returned)".
--
-- SalesMaster previously had no columns for them (the DTO fields existed but
-- were never persisted), so add two nullable columns. No backfill: older
-- invoices keep NULL and the receipt simply omits the lines.
--
-- Idempotent: each column is added only when missing. Safe to re-run.
-- =============================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.SalesMaster', 'CashTendered') IS NULL
    ALTER TABLE dbo.SalesMaster ADD CashTendered decimal(18, 2) NULL;

IF COL_LENGTH('dbo.SalesMaster', 'BalanceReturned') IS NULL
    ALTER TABLE dbo.SalesMaster ADD BalanceReturned decimal(18, 2) NULL;

COMMIT TRANSACTION;

-- Post-check: both columns must exist.
SELECT c.name, t.name AS Type, c.precision, c.scale, c.is_nullable
FROM sys.columns c
JOIN sys.types t ON t.user_type_id = c.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.SalesMaster')
  AND c.name IN ('CashTendered', 'BalanceReturned')
ORDER BY c.name;
