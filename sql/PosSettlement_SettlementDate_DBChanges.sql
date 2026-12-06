-- POS/MFS Settlement: store the settlement (ledger) date explicitly.
SET XACT_ABORT ON;
BEGIN TRAN;

IF COL_LENGTH('dbo.AccSettlement', 'SettlementDate') IS NULL
BEGIN
    ALTER TABLE dbo.AccSettlement ADD SettlementDate DATE NULL;
END;

EXEC('UPDATE dbo.AccSettlement
SET SettlementDate = CAST(ISNULL(PostedDate, CreatedDate) AS DATE)
WHERE SettlementDate IS NULL;');

COMMIT;
GO
SELECT TOP 5 SettlementId, TransactionDate, SettlementDate, CreatedDate, PostedDate
FROM dbo.AccSettlement ORDER BY SettlementId DESC;
