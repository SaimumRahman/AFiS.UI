-- Stock ledger integrity and opening-list performance.
-- Idempotent. Safe only when no duplicate active StoreId/ItemID rows exist.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_StockMaster_ActiveStoreItem' AND object_id = OBJECT_ID('dbo.StockMaster'))
    CREATE UNIQUE INDEX UQ_StockMaster_ActiveStoreItem
        ON dbo.StockMaster (StoreId, ItemID)
        WHERE IsDeleted = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StockDetail_OpeningList' AND object_id = OBJECT_ID('dbo.StockDetail'))
    CREATE NONCLUSTERED INDEX IX_StockDetail_OpeningList
        ON dbo.StockDetail (TransactionTypeID, StoreId, TransactionNo, TransactionID)
        INCLUDE (StockDate, ReceiveQty, ReceiveValue, ItemID, ItemCode, CreatedBy, CreatedRemarks, IsDeleted);
GO

PRINT 'StockIntegrity_DBChanges.sql complete.';
GO
