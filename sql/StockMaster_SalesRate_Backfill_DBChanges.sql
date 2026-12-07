-- StockMaster.SalesRate backfill (root-cause repair, not a read-side fallback).
--
-- SalesRate was only written by certain stock receipts: new rows started at 0 when the
-- caller passed no rate, StockOut created rows with a hard-coded 0, and nothing ever
-- reconciled the column with Items.SalePrice. This script repairs every existing row
-- that has no rate while its item does have a sale price.
--
-- Idempotent: rows with a positive SalesRate (or items without a price) are untouched.
SET XACT_ABORT ON;
-- StockMaster participates in indexed/computed objects; the required SET options
-- must be on for any write (sqlcmd defaults QUOTED_IDENTIFIER to OFF).
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRAN;

-- Report first: these are the rows that will be repaired.
SELECT sm.StockID, sm.StoreId, st.Name AS StoreName, sm.ItemID, i.Barcode,
       sm.SalesRate AS OldSalesRate, i.SalePrice AS NewSalesRate
FROM dbo.StockMaster sm
JOIN dbo.Items i ON i.Id = sm.ItemID
LEFT JOIN dbo.Stores st ON st.Id = sm.StoreId
WHERE ISNULL(sm.SalesRate, 0) = 0
  AND ISNULL(i.SalePrice, 0) > 0
ORDER BY sm.StoreId, sm.ItemID;

UPDATE sm
SET sm.SalesRate = i.SalePrice
FROM dbo.StockMaster sm
JOIN dbo.Items i ON i.Id = sm.ItemID
WHERE ISNULL(sm.SalesRate, 0) = 0
  AND ISNULL(i.SalePrice, 0) > 0;

SELECT @@ROWCOUNT AS RowsRepaired;

COMMIT;

-- Post-check: no stock row may stay at 0 while its item has a price.
SELECT COUNT(*) AS StillZero
FROM dbo.StockMaster sm
JOIN dbo.Items i ON i.Id = sm.ItemID
WHERE ISNULL(sm.SalesRate, 0) = 0 AND ISNULL(i.SalePrice, 0) > 0;
