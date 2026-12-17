/*
    Measurement unit correction - items 01-26022-* (Ids 2084-2089)
    ---------------------------------------------------------------
    These PANJABI FABRICS rows were created as PCS while their opening
    stock was entered in fractional lengths (11.20 + 2.50 = 13.70).
    A piece can never be fractional, and the fabric siblings
    (01-26021-*) are Meter - so the unit is corrected to MTR (2008)
    everywhere it was stamped: item master, stock ledger, sale/booking
    lines, transfer details and requisition details.

    Idempotent: only rows still on the PCS unit (2007) are touched.
    No trigger is disabled.
*/
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRAN;

DECLARE @LengthUnitId int =
    (SELECT TOP 1 Id FROM dbo.MesurementUnits WHERE UPPER(LTRIM(RTRIM(Name))) IN ('MTR','METER','METERS','METRE','METRES') ORDER BY Id);
DECLARE @LengthUnitName nvarchar(50) =
    (SELECT TOP 1 Name FROM dbo.MesurementUnits WHERE Id = @LengthUnitId);

IF @LengthUnitId IS NULL
BEGIN
    RAISERROR('No Meter measurement unit found - aborting.', 16, 1);
    ROLLBACK;
    RETURN;
END

-- Target items: the 01-26022 fabric family that still carries a non-length unit.
DECLARE @Targets TABLE (ItemId int PRIMARY KEY);
INSERT INTO @Targets (ItemId)
SELECT i.Id
FROM dbo.Items i
JOIN dbo.MesurementUnits mu ON mu.Id = i.MesurementUnitId
WHERE i.Barcode LIKE '01-26022-%'
  AND mu.Id <> @LengthUnitId
  AND EXISTS (SELECT 1 FROM dbo.StockMaster sm
              WHERE sm.ItemID = i.Id AND ISNULL(sm.IsDeleted,0) = 0
                AND sm.CurrentStock <> FLOOR(sm.CurrentStock));

-- 1. Item master
UPDATE i
SET MesurementUnitId = @LengthUnitId,
    UpdatedDate = GETDATE()
FROM dbo.Items i
JOIN @Targets t ON t.ItemId = i.Id;

-- 2. Stock ledger (master + detail)
UPDATE sm
SET UOMID = @LengthUnitId
FROM dbo.StockMaster sm
JOIN @Targets t ON t.ItemId = sm.ItemID;

UPDATE sd
SET UOMID = @LengthUnitId
FROM dbo.StockDetail sd
JOIN @Targets t ON t.ItemId = sd.ItemID;

-- 3. Sale lines
UPDATE d
SET UomId = @LengthUnitId, UomName = @LengthUnitName
FROM dbo.SalesDetails d
JOIN @Targets t ON t.ItemId = d.ItemId;

-- 4. Booking lines
UPDATE d
SET UomId = @LengthUnitId, UomName = @LengthUnitName
FROM dbo.BookingDetail d
JOIN @Targets t ON t.ItemId = d.ItemId;

-- 5. Transfer lines
UPDATE d
SET UnitID = @LengthUnitId
FROM dbo.TransferDetail d
JOIN @Targets t ON t.ItemId = d.ItemID;

-- 6. Requisition lines carry no unit column on this schema - the unit is
--    resolved from the item master, which step 1 already corrected.

COMMIT;

-- Review: corrected items and their remaining stock
SELECT i.Id, i.Barcode, i.Name, mu.Name AS Unit, mu.AllowsDecimal,
       sm.StoreId, sm.CurrentStock, sm.UOMID
FROM dbo.Items i
JOIN dbo.MesurementUnits mu ON mu.Id = i.MesurementUnitId
LEFT JOIN dbo.StockMaster sm ON sm.ItemID = i.Id AND ISNULL(sm.IsDeleted,0) = 0
WHERE i.Barcode LIKE '01-26022-%'
ORDER BY i.Id, sm.StoreId;
