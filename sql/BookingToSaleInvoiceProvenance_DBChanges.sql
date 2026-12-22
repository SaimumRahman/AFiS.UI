/*
    Booking -> Sale invoice provenance
    ----------------------------------
    Deployment order:
      1. Run this script against the target AFiS database.
      2. Deploy the Business API and UI assemblies.
      3. Recycle the API/UI application pools and hard-reload the browser.

    Why
    ---
    When a booking is paid off (or delivered) it is converted into a sales
    invoice. Until now the new sale had no link back to the booking, so a
    reprinted invoice could not show the booking number, booking date or the
    advance payments collected while it was still a booking.

    This migration adds three nullable columns to SalesMaster:
      SourceBookingMasterId - BookingMaster.BookingMasterId it came from
      BookingNo              - the original BK-... booking number
      BookingDate            - BookingMaster.CreatedDate

    The conversion handler now stamps these columns, and links every
    PaymentTransaction row of the booking (BookingMasterId) to the new sale by
    setting its SalesMasterId (BookingMasterId is kept as the audit trail).
    That makes the advance and final payments visible on the converted invoice
    with their own payment date and mode.

    Notes
    -----
    - No existing data is deleted or rewritten, and no historical invoice is
      guessed. Sales converted before this migration simply keep NULL
      provenance; reprints show the normal payment block.
    - Re-running this script is safe.
*/

SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRANSACTION;

IF COL_LENGTH('dbo.SalesMaster', 'SourceBookingMasterId') IS NULL
BEGIN
    ALTER TABLE dbo.SalesMaster
        ADD SourceBookingMasterId INT NULL;
END;

IF COL_LENGTH('dbo.SalesMaster', 'BookingNo') IS NULL
BEGIN
    ALTER TABLE dbo.SalesMaster
        ADD BookingNo NVARCHAR(50) NULL;
END;

IF COL_LENGTH('dbo.SalesMaster', 'BookingDate') IS NULL
BEGIN
    ALTER TABLE dbo.SalesMaster
        ADD BookingDate DATETIME NULL;
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_SalesMaster_SourceBooking'
      AND object_id = OBJECT_ID('dbo.SalesMaster')
)
BEGIN
    -- Dynamic SQL defers compilation until after ALTER TABLE has added the
    -- column in this same sqlcmd batch.
    EXEC sys.sp_executesql N'
        CREATE INDEX IX_SalesMaster_SourceBooking
            ON dbo.SalesMaster (SourceBookingMasterId);';
END;

COMMIT TRANSACTION;

/*
    Read-only review: converted invoices will show their booking reference here.
    Historical conversions stay NULL by design (no guessing).
*/
EXEC sys.sp_executesql N'
SELECT
    sm.SaleMasterId,
    sm.InvoiceNo,
    sm.SourceBookingMasterId,
    sm.BookingNo,
    sm.BookingDate,
    sm.CreatedDate
FROM dbo.SalesMaster sm
WHERE sm.SourceBookingMasterId IS NOT NULL
ORDER BY sm.SaleMasterId DESC;';
