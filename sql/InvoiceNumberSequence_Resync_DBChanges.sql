-- =============================================================================
-- InvoiceNumberSequence_Resync_DBChanges.sql
--
-- Repairs dbo.InvoiceNumberSequence so the next number always follows the
-- highest number actually printed on a document. It only ever RAISES a
-- counter, never lowers one and never renumbers an existing document
-- (invoice numbers are printed, stored in the GL source_ref and referenced by
-- booking provenance, so existing numbers must stay stable).
--
-- Why it is needed: the POS used to fetch an invoice number on every page load
-- and cart reset, so the counter ran far ahead of the data (e.g. GEC sales:
-- counter 72, highest invoice 0070) and numbers appeared to jump.
--
-- It also seeds the yearly Swap / Loan counters used by
-- TreasuryRepository.NextTreasuryNoAsync (they used to be random).
--
-- Idempotent: running it twice changes nothing the second time.
-- =============================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

PRINT '--- Before ---';
SELECT StoreId, StoreCode, InvoiceType, Year, Month, LastSequenceNumber
FROM dbo.InvoiceNumberSequence
ORDER BY StoreId, InvoiceType, Year, Month;

BEGIN TRAN;

-- -----------------------------------------------------------------------------
-- 1. Sales / Booking: per store, per YYMM, up to the highest printed sequence.
--    The number shape is PREFIX-STORE-YYMM-SSSS, so the last 4 chars are the
--    sequence and the 4 chars before the preceding dash are YYMM.
-- -----------------------------------------------------------------------------
;WITH Src AS (
    SELECT sm.StoreId,
           'Sales' AS InvoiceType,
           TRY_CAST(SUBSTRING(sm.InvoiceNo, LEN(sm.InvoiceNo) - 8, 2) AS int) AS Yy,
           TRY_CAST(SUBSTRING(sm.InvoiceNo, LEN(sm.InvoiceNo) - 6, 2) AS int) AS Mm,
           TRY_CAST(RIGHT(sm.InvoiceNo, 4) AS int) AS Seq
    FROM dbo.SalesMaster sm
    WHERE sm.InvoiceNo LIKE 'INV-%-[0-9][0-9][0-9][0-9]-[0-9][0-9][0-9][0-9]'
    UNION ALL
    SELECT bm.StoreId,
           'Booking',
           TRY_CAST(SUBSTRING(bm.InvoiceNo, LEN(bm.InvoiceNo) - 8, 2) AS int),
           TRY_CAST(SUBSTRING(bm.InvoiceNo, LEN(bm.InvoiceNo) - 6, 2) AS int),
           TRY_CAST(RIGHT(bm.InvoiceNo, 4) AS int)
    FROM dbo.BookingMaster bm
    WHERE bm.InvoiceNo LIKE 'BK-%-[0-9][0-9][0-9][0-9]-[0-9][0-9][0-9][0-9]'
), Agg AS (
    SELECT StoreId, InvoiceType, Yy, Mm, MAX(Seq) AS MaxSeq
    FROM Src
    WHERE Yy BETWEEN 0 AND 99 AND Mm BETWEEN 1 AND 12 AND Seq > 0
    GROUP BY StoreId, InvoiceType, Yy, Mm
)
MERGE dbo.InvoiceNumberSequence WITH (HOLDLOCK) AS t
USING Agg AS s
   ON t.StoreId = s.StoreId AND t.InvoiceType = s.InvoiceType
  AND t.Year = s.Yy      AND t.Month = s.Mm
WHEN MATCHED AND t.LastSequenceNumber < s.MaxSeq THEN
    UPDATE SET LastSequenceNumber = s.MaxSeq, UpdatedDate = GETDATE()
WHEN NOT MATCHED THEN
    INSERT (StoreId, StoreCode, InvoiceType, Year, Month, LastSequenceNumber, CreatedDate, UpdatedDate)
    VALUES (s.StoreId,
            ISNULL((SELECT TOP 1 st.Code FROM dbo.Stores st WHERE st.Id = s.StoreId), 'XXX'),
            s.InvoiceType, s.Yy, s.Mm, s.MaxSeq, GETDATE(), GETDATE());

-- -----------------------------------------------------------------------------
-- 2. Cash swap / branch loan: yearly counters (Month = 0), seeded from the
--    highest existing numeric suffix. Old numbers are CS-2026-616 style, the
--    new ones are zero-padded (CS-2026-0897).
-- -----------------------------------------------------------------------------
;WITH Sw AS (
    SELECT FromStoreId AS StoreId,
           TRY_CAST(SUBSTRING(SwapNo, 4, 4) AS int) % 100 AS Yy,
           TRY_CAST(RIGHT(SwapNo, CHARINDEX('-', REVERSE(SwapNo)) - 1) AS int) AS Seq
    FROM dbo.AccCashSwap
    WHERE SwapNo LIKE 'CS-[0-9][0-9][0-9][0-9]-%'
), Ln AS (
    SELECT SenderStoreId AS StoreId,
           TRY_CAST(SUBSTRING(LoanNo, 4, 4) AS int) % 100 AS Yy,
           TRY_CAST(RIGHT(LoanNo, CHARINDEX('-', REVERSE(LoanNo)) - 1) AS int) AS Seq
    FROM dbo.AccBranchLoan
    WHERE LoanNo LIKE 'LN-[0-9][0-9][0-9][0-9]-%'
), Trs AS (
    SELECT StoreId, 'Swap' AS InvoiceType, Yy, MAX(Seq) AS MaxSeq FROM Sw
    WHERE Yy IS NOT NULL AND Seq IS NOT NULL GROUP BY StoreId, Yy
    UNION ALL
    SELECT StoreId, 'Loan', Yy, MAX(Seq) FROM Ln
    WHERE Yy IS NOT NULL AND Seq IS NOT NULL GROUP BY StoreId, Yy
)
MERGE dbo.InvoiceNumberSequence WITH (HOLDLOCK) AS t
USING Trs AS s
   ON t.StoreId = s.StoreId AND t.InvoiceType = s.InvoiceType
  AND t.Year = s.Yy      AND t.Month = 0
WHEN MATCHED AND t.LastSequenceNumber < s.MaxSeq THEN
    UPDATE SET LastSequenceNumber = s.MaxSeq, UpdatedDate = GETDATE()
WHEN NOT MATCHED THEN
    INSERT (StoreId, StoreCode, InvoiceType, Year, Month, LastSequenceNumber, CreatedDate, UpdatedDate)
    VALUES (s.StoreId,
            ISNULL((SELECT TOP 1 st.Code FROM dbo.Stores st WHERE st.Id = s.StoreId), 'XXX'),
            s.InvoiceType, s.Yy, 0, s.MaxSeq, GETDATE(), GETDATE());

COMMIT;

PRINT '--- After ---';
SELECT StoreId, StoreCode, InvoiceType, Year, Month, LastSequenceNumber
FROM dbo.InvoiceNumberSequence
ORDER BY StoreId, InvoiceType, Year, Month;

PRINT 'Note: a counter that is ahead of its data keeps its value on purpose (numbers are never reused).';
PRINT 'InvoiceNumberSequence_Resync_DBChanges.sql complete.';
