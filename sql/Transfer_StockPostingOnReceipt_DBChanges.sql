/*
    Transfer stock posting on receipt
    ---------------------------------
    Deployment order:
      1. Run this script against the target AFiS database.
      2. Deploy the Business API and UI assemblies.
      3. Recycle the API/UI application pools.

    Before this change every transfer posted StockOut + StockIn when the
    transfer was created. Existing detail rows are therefore backfilled as
    already posted, exactly once, so receiving an old dispatched transfer
    cannot duplicate its stock movement.

    The backfill runs only when IsStockPosted is first added. Re-running this
    script is safe and will never mark newly-created, unreceived lines posted.
*/

SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRANSACTION;

DECLARE @AddedIsStockPosted BIT = 0;

IF COL_LENGTH('dbo.TransferDetail', 'IsStockPosted') IS NULL
BEGIN
    ALTER TABLE dbo.TransferDetail
        ADD IsStockPosted BIT NOT NULL
            CONSTRAINT DF_TransferDetail_IsStockPosted DEFAULT (0);

    SET @AddedIsStockPosted = 1;
END;

IF COL_LENGTH('dbo.TransferDetail', 'StockPostedAt') IS NULL
BEGIN
    ALTER TABLE dbo.TransferDetail
        ADD StockPostedAt DATETIME NULL;
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_TransferDetail_StockPosting'
      AND object_id = OBJECT_ID('dbo.TransferDetail')
)
BEGIN
    -- Dynamic SQL defers compilation until after ALTER TABLE has added the
    -- column in this same sqlcmd batch.
    EXEC sys.sp_executesql N'
        CREATE INDEX IX_TransferDetail_StockPosting
            ON dbo.TransferDetail (TransferID, IsStockPosted, IsDeleted);';
END;

IF @AddedIsStockPosted = 1
BEGIN
    -- All rows that existed before the migration were posted by the old
    -- create-time transfer handler. Preserve that history and prevent a
    -- second posting when an old dispatched transfer is received.
    EXEC sys.sp_executesql N'
        UPDATE dbo.TransferDetail
        SET
            IsStockPosted = 1,
            StockPostedAt = COALESCE(StockPostedAt, UpdatedAt, CreatedAt)
        WHERE ISNULL(IsStockPosted, 0) = 0;';
END;

COMMIT TRANSACTION;

/*
    Read-only review report: old transfer StockDetail rows were written with
    TranDtlId = 0 because the create-time handler did not yet have the inserted
    detail identity. These rows are retained for audit; no data is deleted or
    rewritten by this migration.
*/
EXEC sys.sp_executesql N'
SELECT
    tm.TransferId,
    tm.TransferNo,
    td.TransferDetailId,
    td.ItemID,
    i.Barcode,
    td.IssueQty,
    tm.StoreId AS FromStoreId,
    tm.ToStoreId,
    tm.IsDispatched,
    tm.IsReceived,
    td.IsReceived AS DetailReceived,
    td.IsStockPosted,
    COUNT(sd.StockDetailId) AS LegacyStockDetailRowsWithZeroDetailId
FROM dbo.TransferMaster tm
INNER JOIN dbo.TransferDetail td ON td.TransferID = tm.TransferId
INNER JOIN dbo.Items i ON i.Id = td.ItemID
INNER JOIN dbo.StockDetail sd
    ON sd.TransactionID = tm.TransferId
   AND sd.TranDtlId = 0
   AND sd.ItemID = td.ItemID
   AND sd.IsDeleted = 0
WHERE tm.IsDeleted = 0
  AND td.IsDeleted = 0
GROUP BY
    tm.TransferId,
    tm.TransferNo,
    td.TransferDetailId,
    td.ItemID,
    i.Barcode,
    td.IssueQty,
    tm.StoreId,
    tm.ToStoreId,
    tm.IsDispatched,
    tm.IsReceived,
    td.IsReceived,
    td.IsStockPosted
ORDER BY tm.TransferId DESC, td.TransferDetailId;';
