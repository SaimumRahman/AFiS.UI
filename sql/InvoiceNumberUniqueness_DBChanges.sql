-- =============================================================================
-- InvoiceNumberUniqueness_DBChanges.sql
--
-- Adds a filtered unique index on SalesMaster.InvoiceNo and
-- BookingMaster.InvoiceNo so the same invoice number can never be issued twice
-- (the sequence MERGE is already atomic, but nothing at the table level stopped
-- a duplicate from being written).
--
-- The filter excludes empty numbers: a held draft intentionally carries no
-- invoice number until it is converted (InvoiceNo is NOT NULL, so drafts store
-- '').
--
-- Idempotent. Aborts (without changing anything) if duplicates already exist.
-- =============================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
-- Required SET options for creating/using a filtered index.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;

PRINT '--- Duplicate invoice numbers (must be empty) ---';
SELECT InvoiceNo, COUNT(*) AS Copies, MIN(SaleMasterId) AS FirstId, MAX(SaleMasterId) AS LastId
FROM dbo.SalesMaster
WHERE InvoiceNo IS NOT NULL AND InvoiceNo <> ''
GROUP BY InvoiceNo
HAVING COUNT(*) > 1;

SELECT InvoiceNo, COUNT(*) AS Copies, MIN(BookingMasterId) AS FirstId, MAX(BookingMasterId) AS LastId
FROM dbo.BookingMaster
WHERE InvoiceNo IS NOT NULL AND InvoiceNo <> ''
GROUP BY InvoiceNo
HAVING COUNT(*) > 1;

IF EXISTS (
    SELECT 1 FROM dbo.SalesMaster
    WHERE InvoiceNo IS NOT NULL AND InvoiceNo <> ''
    GROUP BY InvoiceNo HAVING COUNT(*) > 1)
BEGIN
    THROW 50001, 'SalesMaster has duplicate InvoiceNo values - resolve them before adding the unique index.', 1;
END

IF EXISTS (
    SELECT 1 FROM dbo.BookingMaster
    WHERE InvoiceNo IS NOT NULL AND InvoiceNo <> ''
    GROUP BY InvoiceNo HAVING COUNT(*) > 1)
BEGIN
    THROW 50002, 'BookingMaster has duplicate InvoiceNo values - resolve them before adding the unique index.', 1;
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'UX_SalesMaster_InvoiceNo' AND object_id = OBJECT_ID('dbo.SalesMaster'))
BEGIN
    CREATE UNIQUE INDEX UX_SalesMaster_InvoiceNo
        ON dbo.SalesMaster (InvoiceNo)
        WHERE InvoiceNo IS NOT NULL AND InvoiceNo <> '';
    PRINT 'Created UX_SalesMaster_InvoiceNo.';
END
ELSE PRINT 'UX_SalesMaster_InvoiceNo already exists.';

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'UX_BookingMaster_InvoiceNo' AND object_id = OBJECT_ID('dbo.BookingMaster'))
BEGIN
    CREATE UNIQUE INDEX UX_BookingMaster_InvoiceNo
        ON dbo.BookingMaster (InvoiceNo)
        WHERE InvoiceNo IS NOT NULL AND InvoiceNo <> '';
    PRINT 'Created UX_BookingMaster_InvoiceNo.';
END
ELSE PRINT 'UX_BookingMaster_InvoiceNo already exists.';

PRINT 'InvoiceNumberUniqueness_DBChanges.sql complete.';
