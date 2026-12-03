/*
    Transfer stock-posted backfill correction
    -----------------------------------------
    Deployment order:
      1. Run Transfer_StockPostingOnReceipt_DBChanges.sql (adds the columns and
         backfills every pre-existing detail as already posted).
      2. Run this script against the same database.
      3. Deploy the Business API (the receive handler now posts only lines whose
         IsStockPosted = 0 and marks already-posted legacy lines received only).

    Why this is needed
    ------------------
    The backfill in Transfer_StockPostingOnReceipt_DBChanges.sql assumes every
    row that existed before the migration was posted by the old create-time
    handler. That holds for transfers created before the receipt-posting code
    was deployed, but NOT for a transfer that was created by the new code and
    had not been received yet when the migration ran: its stock was deliberately
    left in the source branch, so nothing was ever posted.

    Such a line ends up with IsStockPosted = 1 and no evidence in dbo.StockDetail.
    Receiving it then posts nothing, and the destination never gets the stock.

    This script re-opens exactly those lines: a not-yet-received detail that is
    flagged posted, but whose transfer has no non-deleted StockDetail row for
    that item, is reset to IsStockPosted = 0 so the receive path will post it.

    Safety:
      * Only unreceived, non-deleted dispatched details are touched.
      * A line with ANY StockDetail row for its transfer + item is left alone,
        so genuinely posted legacy transfers (TranDtlId = 0 rows) are untouched.
      * Idempotent: after the fix no row matches, so re-running changes nothing.
      * One transaction, XACT_ABORT ON. No data is deleted.
*/

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;

IF COL_LENGTH('dbo.TransferDetail', 'IsStockPosted') IS NULL
BEGIN
    RAISERROR('Transfer_StockPostingOnReceipt_DBChanges.sql must be applied first.', 16, 1);
    RETURN;
END;

BEGIN TRANSACTION;

IF OBJECT_ID('tempdb..#ToFix') IS NOT NULL DROP TABLE #ToFix;

SELECT d.TransferDetailId
INTO #ToFix
FROM dbo.TransferDetail d
INNER JOIN dbo.TransferMaster m ON m.TransferId = d.TransferID
WHERE d.IsDeleted = 0
  AND m.IsDeleted = 0
  AND m.IsDispatched = 1
  AND ISNULL(d.IsReceived, 0) = 0
  AND ISNULL(d.IsStockPosted, 0) = 1
  AND NOT EXISTS (
        SELECT 1
        FROM dbo.StockDetail s
        WHERE s.IsDeleted = 0
          AND s.TransactionID = m.TransferId
          AND s.ItemID = d.ItemID
  );

/* Review report: what will be re-opened. */
SELECT
    d.TransferDetailId,
    d.TransferID,
    m.TransferNo,
    m.StoreId AS FromStoreId,
    m.ToStoreId,
    d.ItemID,
    i.Barcode,
    d.IssueQty,
    d.IsReceived,
    d.IsStockPosted,
    d.StockPostedAt
FROM #ToFix f
INNER JOIN dbo.TransferDetail d ON d.TransferDetailId = f.TransferDetailId
INNER JOIN dbo.TransferMaster m ON m.TransferId = d.TransferID
LEFT JOIN dbo.Items i ON i.Id = d.ItemID
ORDER BY d.TransferID DESC, d.TransferDetailId;

UPDATE d
SET
    IsStockPosted = 0,
    StockPostedAt = NULL,
    UpdatedAt     = GETDATE(),
    UpdateRemark  = 'Reopened by stock backfill correction'
FROM dbo.TransferDetail d
INNER JOIN #ToFix f ON f.TransferDetailId = d.TransferDetailId;

SELECT
    @@ROWCOUNT AS RowsReopened,
    'Re-opened lines will post their stock when the transfer is received.' AS Result;

COMMIT TRANSACTION;

/* Post-check: must return no rows. */
SELECT
    d.TransferDetailId,
    d.TransferID,
    m.TransferNo,
    d.IsStockPosted
FROM dbo.TransferDetail d
INNER JOIN dbo.TransferMaster m ON m.TransferId = d.TransferID
WHERE d.IsDeleted = 0
  AND m.IsDeleted = 0
  AND ISNULL(d.IsReceived, 0) = 0
  AND ISNULL(d.IsStockPosted, 0) = 1
  AND NOT EXISTS (
        SELECT 1
        FROM dbo.StockDetail s
        WHERE s.IsDeleted = 0
          AND s.TransactionID = m.TransferId
          AND s.ItemID = d.ItemID
  );
