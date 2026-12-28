/*
 * Backfill sa_stock_lot from existing Purchases/PurchaseItems.
 * Idempotent: skips if lots already exist for that purchase item.
 */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    INSERT INTO dbo.sa_stock_lot (StoreId, ItemId, PurchaseItemId, PurchaseDate, ReceivedQty, RemainingQty, UnitCost)
    SELECT p.StoreId,
           pi.ItemId,
           pi.Id,
           ISNULL(p.PurchaseDate, GETDATE()),
           pi.Quantity,
           pi.Quantity,
           CASE WHEN pi.Quantity > 0 THEN pi.PurchasePrice ELSE 0 END
    FROM dbo.Purchases p
    JOIN dbo.PurchaseItems pi ON pi.PurchaseId = p.Id
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.sa_stock_lot l WHERE l.PurchaseItemId = pi.Id
    )
      AND pi.Quantity > 0;

    COMMIT TRAN;
    PRINT 'StockAudit_LotBackfill applied.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@msg, 16, 1);
END CATCH;
GO
