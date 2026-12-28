/*
 * Stale Draft SalesDetails cleanup
 * ==========================================================================
 * Problem:
 *   Some finalized invoices (SalesMaster.IsDraft = 0) have SalesDetails rows
 *   with IsDraft = 1. The POS availability query (StockRepository.
 *   GetAvailabilityByItemAsync) counts ANY SalesDetails.IsDraft = 1 as a
 *   draft reservation, so these stale flags hide real stock (Available 0
 *   while Physical > 0).
 *
 * What this script does:
 *   Hard-deletes SalesDetails rows that are flagged IsDraft = 1 while their
 *   parent SalesMaster is NOT a draft (IsDraft = 0 / NULL) and not deleted.
 *   Stock was already issued for these invoices, so the detail rows are
 *   redundant reservations, not live drafts.
 *
 * Scope:
 *   - Fiaz_Dev run on 2026-12-28: 4 invoices, 119 rows, 165 qty, 65 items.
 *   - Live: run the REVIEW query first to see how many rows would be removed.
 *
 * SAFETY:
 *   - Run inside a transaction; review before commit.
 *   - Take a backup first (see below).
 *   - No foreign keys reference SalesDetails, so DELETE is referentially safe.
 *   - Does NOT touch SalesMaster, StockMaster, StockDetail, GL, payments.
 *
 * ==========================================================================
 * 0) BACKUP (run on the server / via sqlcmd before anything else)
 * ==========================================================================
 * BACKUP DATABASE [AFiSDb]
 *   TO DISK = N'C:\...\AFiSDb_pre_staledraftcleanup_YYYYMMDD.bak'
 *   WITH FORMAT, INIT, COMPRESSION;
 *
 * ==========================================================================
 * 1) REVIEW (read-only) - run first, check counts
 * ==========================================================================
 */
SET NOCOUNT ON;

-- How many stale rows would be removed, by store
SELECT
    s.StoreId,
    COUNT(DISTINCT s.SaleMasterId) AS Invoices,
    COUNT(*)                       AS DetailRows,
    SUM(ISNULL(sd.Qty, 0))         AS TotalQty,
    COUNT(DISTINCT sd.ItemId)      AS DistinctItems
FROM SalesDetails sd
JOIN SalesMaster s ON s.SaleMasterId = sd.SalesMasterId
WHERE sd.IsDraft = 1
  AND ISNULL(sd.IsDeleted, 0) = 0
  AND ISNULL(s.IsDeleted, 0) = 0
  AND ISNULL(s.IsDraft, 0) = 0
GROUP BY s.StoreId;

-- List the affected invoices
SELECT s.SaleMasterId, s.InvoiceNo, s.StoreId, s.IsPaid, s.TotalBill, s.TotalPaid, s.TotalDue,
       COUNT(*) AS StaleRows, SUM(ISNULL(sd.Qty,0)) AS StaleQty, s.CreatedDate
FROM SalesDetails sd
JOIN SalesMaster s ON s.SaleMasterId = sd.SalesMasterId
WHERE sd.IsDraft = 1
  AND ISNULL(sd.IsDeleted, 0) = 0
  AND ISNULL(s.IsDeleted, 0) = 0
  AND ISNULL(s.IsDraft, 0) = 0
GROUP BY s.SaleMasterId, s.InvoiceNo, s.StoreId, s.IsPaid, s.TotalBill, s.TotalPaid, s.TotalDue, s.CreatedDate
ORDER BY s.SaleMasterId;

/*
 * ==========================================================================
 * 2) APPLY (run only after review + backup)
 * ==========================================================================
 */
BEGIN TRY
    BEGIN TRAN;

    DELETE FROM SalesDetails
    WHERE IsDraft = 1
      AND ISNULL(IsDeleted, 0) = 0
      AND EXISTS (
            SELECT 1
            FROM SalesMaster s
            WHERE s.SaleMasterId = SalesDetails.SalesMasterId
              AND ISNULL(s.IsDeleted, 0) = 0
              AND ISNULL(s.IsDraft, 0) = 0
      );

    -- Verify: should be 0
    DECLARE @remaining INT;
    SELECT @remaining = COUNT(*)
    FROM SalesDetails sd
    JOIN SalesMaster s ON s.SaleMasterId = sd.SalesMasterId
    WHERE sd.IsDraft = 1
      AND ISNULL(sd.IsDeleted, 0) = 0
      AND ISNULL(s.IsDeleted, 0) = 0
      AND ISNULL(s.IsDraft, 0) = 0;

    IF @remaining <> 0
    BEGIN
        ROLLBACK TRAN;
        RAISERROR('Verification failed: stale draft rows remain. Rolled back.', 16, 1);
    END
    ELSE
    BEGIN
        COMMIT TRAN;
        PRINT 'Stale draft SalesDetails rows deleted successfully.';
    END
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@msg, 16, 1);
END CATCH;

/*
 * ==========================================================================
 * 3) ROLLBACK (manual, if needed before commit)
 * ==========================================================================
 *   Restore from the backup taken in step 0:
 *   RESTORE DATABASE [AFiSDb] FROM DISK = N'...\AFiSDb_pre_staledraftcleanup_YYYYMMDD.bak'
 *     WITH REPLACE, RECOVERY;
 *
 * ==========================================================================
 * 4) RECOMMENDED CODE HARDENING (prevents recurrence)
 * ==========================================================================
 *   In JM.Application/Repositories/R_Stock/StockRepository.cs,
 *   GetAvailabilityByItemAsync, the DraftQty OUTER APPLY should also require
 *   the parent master to be a draft:
 *
 *       AND ISNULL(s.IsDraft, 0) = 1
 *
 *   inside:
 *       SELECT SUM(sd.Qty) AS DraftQty
 *       FROM SalesDetails sd
 *       JOIN SalesMaster s ON s.SaleMasterId = sd.SalesMasterId
 *       WHERE sd.ItemId = i.Id
 *         AND sd.StoreId = x.StoreId
 *         AND sd.IsDraft = 1
 *         AND (sd.IsDeleted IS NULL OR sd.IsDeleted = 0)
 *         AND (s.IsDeleted IS NULL OR s.IsDeleted = 0)
 *         AND ISNULL(s.IsDraft, 0) = 1   -- <-- add this
 *         AND (@ExcludeDraftSaleMasterId IS NULL OR s.SaleMasterId <> @ExcludeDraftSaleMasterId)
 *
 *   This makes a stale detail flag unable to reserve stock even if it
 *   appears again.
 */
