-- Purchase draft round-trip parity with Items.IsRawMaterial.
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF COL_LENGTH('dbo.PurchaseDraftItems', 'IsRawMaterial') IS NULL
    ALTER TABLE dbo.PurchaseDraftItems
        ADD IsRawMaterial BIT NOT NULL CONSTRAINT DF_PurchaseDraftItems_IsRawMaterial DEFAULT (0) WITH VALUES;
GO
PRINT 'PurchaseDraftItems_IsRawMaterial_DBChanges.sql complete.';
GO
