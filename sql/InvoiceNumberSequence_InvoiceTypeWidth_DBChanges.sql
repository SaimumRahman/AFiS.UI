-- InvoiceNumberSequence.InvoiceType is NVARCHAR(20), i.e. 10 characters.
-- StockOpening needs 13 characters. Widen it without touching existing rows.
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF COL_LENGTH('dbo.InvoiceNumberSequence', 'InvoiceType') IS NOT NULL
   AND COL_LENGTH('dbo.InvoiceNumberSequence', 'InvoiceType') < 80
    ALTER TABLE dbo.InvoiceNumberSequence ALTER COLUMN InvoiceType NVARCHAR(40) NOT NULL;
GO
PRINT 'InvoiceNumberSequence_InvoiceTypeWidth_DBChanges.sql complete.';
GO
