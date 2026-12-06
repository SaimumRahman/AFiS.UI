-- Moves POS-booking reservation (BookingDetail.StoreId) to the receiving branch for
-- cross-store booking transfers that have already been received.
-- Fixes: source branch shows phantom Booked qty while destination shows Physical with
-- Booked 0, allowing the reserved stock to be sold by someone else.
-- Safe to re-run (idempotent): only rows still pinned to the transfer source are moved.
SET XACT_ABORT ON;
BEGIN TRAN;

SELECT bd.BookingDetailId, bd.BookingMasterId, bd.ItemId, bd.Barcode, bd.Qty,
       bd.StoreId AS OldStoreId, tm.StoreId AS SourceStoreId, tm.ToStoreId AS NewStoreId,
       bm.InvoiceNo, tm.TransferNo
FROM dbo.BookingDetail bd
INNER JOIN dbo.BookingMaster bm ON bm.BookingMasterId = bd.BookingMasterId
INNER JOIN dbo.InvRequisitionMaster rm
    ON rm.SourceType = 2 AND rm.SourceId = bm.BookingMasterId
INNER JOIN dbo.TransferMaster tm
    ON tm.RequisitionID = rm.RequisitionID
   AND ISNULL(tm.IsDispatched,0) = 1
   AND ISNULL(tm.IsReceived,0) = 1
   AND ISNULL(tm.IsCancelled,0) = 0
   AND ISNULL(tm.IsDeleted,0) = 0
INNER JOIN dbo.TransferDetail td
    ON td.TransferID = tm.TransferId AND td.ItemID = bd.ItemId
   AND ISNULL(td.IsDeleted,0) = 0
   AND ISNULL(td.IsReceived,0) = 1
WHERE tm.ToStoreId IS NOT NULL
  AND bd.StoreId = tm.StoreId          -- still pinned to source (broken)
  AND ISNULL(bd.IsDeleted,0) = 0
  AND ISNULL(bm.IsDeleted,0) = 0;

UPDATE bd
SET bd.StoreId = tm.ToStoreId
FROM dbo.BookingDetail bd
INNER JOIN dbo.BookingMaster bm ON bm.BookingMasterId = bd.BookingMasterId
INNER JOIN dbo.InvRequisitionMaster rm
    ON rm.SourceType = 2 AND rm.SourceId = bm.BookingMasterId
INNER JOIN dbo.TransferMaster tm
    ON tm.RequisitionID = rm.RequisitionID
   AND ISNULL(tm.IsDispatched,0) = 1
   AND ISNULL(tm.IsReceived,0) = 1
   AND ISNULL(tm.IsCancelled,0) = 0
   AND ISNULL(tm.IsDeleted,0) = 0
INNER JOIN dbo.TransferDetail td
    ON td.TransferID = tm.TransferId AND td.ItemID = bd.ItemId
   AND ISNULL(td.IsDeleted,0) = 0
   AND ISNULL(td.IsReceived,0) = 1
WHERE tm.ToStoreId IS NOT NULL
  AND bd.StoreId = tm.StoreId
  AND ISNULL(bd.IsDeleted,0) = 0
  AND ISNULL(bm.IsDeleted,0) = 0;

SELECT @@ROWCOUNT AS RowsMoved;

-- Post-check: should return no rows.
SELECT bd.BookingDetailId, bd.BookingMasterId, bd.ItemId, bd.StoreId AS StuckAtStoreId, tm.ToStoreId
FROM dbo.BookingDetail bd
INNER JOIN dbo.BookingMaster bm ON bm.BookingMasterId = bd.BookingMasterId
INNER JOIN dbo.InvRequisitionMaster rm ON rm.SourceType = 2 AND rm.SourceId = bm.BookingMasterId
INNER JOIN dbo.TransferMaster tm ON tm.RequisitionID = rm.RequisitionID
   AND ISNULL(tm.IsDispatched,0) = 1 AND ISNULL(tm.IsReceived,0) = 1
   AND ISNULL(tm.IsCancelled,0) = 0 AND ISNULL(tm.IsDeleted,0) = 0
INNER JOIN dbo.TransferDetail td ON td.TransferID = tm.TransferId AND td.ItemID = bd.ItemId
   AND ISNULL(td.IsDeleted,0) = 0 AND ISNULL(td.IsReceived,0) = 1
WHERE tm.ToStoreId IS NOT NULL AND bd.StoreId = tm.StoreId
  AND ISNULL(bd.IsDeleted,0) = 0 AND ISNULL(bm.IsDeleted,0) = 0;

COMMIT;
