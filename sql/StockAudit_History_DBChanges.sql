/*
 * Stock Audit history / soft-cancel / restart support
 * ==========================================================================
 * Idempotent, single transaction, XACT_ABORT.
 * ==========================================================================
 */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    /* ---------- Allow 'cancelled' status ---------- */
    IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_sa_audit_header_Status' AND parent_object_id = OBJECT_ID(N'dbo.sa_audit_header'))
    BEGIN
        ALTER TABLE dbo.sa_audit_header DROP CONSTRAINT CK_sa_audit_header_Status;
    END
    ALTER TABLE dbo.sa_audit_header ADD CONSTRAINT CK_sa_audit_header_Status
        CHECK (Status IN (N'counting',N'with_manager',N'with_director',N'approved',N'rejected',N'cancelled'));

    /* ---------- Cancellation metadata ---------- */
    IF COL_LENGTH(N'dbo.sa_audit_header', N'CancelledAt') IS NULL
        ALTER TABLE dbo.sa_audit_header ADD CancelledAt DATETIME NULL;
    IF COL_LENGTH(N'dbo.sa_audit_header', N'CancelledBy') IS NULL
        ALTER TABLE dbo.sa_audit_header ADD CancelledBy INT NULL;
    IF COL_LENGTH(N'dbo.sa_audit_header', N'CancelReason') IS NULL
        ALTER TABLE dbo.sa_audit_header ADD CancelReason NVARCHAR(500) NULL;

    /* ---------- Scope lock index (StoreId + full scope, NULL-safe) ---------- */
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_sa_audit_header_OneOpenPerStore' AND object_id = OBJECT_ID(N'dbo.sa_audit_header'))
        DROP INDEX UX_sa_audit_header_OneOpenPerStore ON dbo.sa_audit_header;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_sa_audit_header_OneOpenPerScope' AND object_id = OBJECT_ID(N'dbo.sa_audit_header'))
        CREATE UNIQUE INDEX UX_sa_audit_header_OneOpenPerScope
            ON dbo.sa_audit_header (StoreId, ScopeGroupId, ScopeProductId, ScopeSubId)
            WHERE Status IN ('counting', 'with_manager', 'with_director');

    COMMIT TRAN;
    PRINT 'StockAudit_History_DBChanges.sql applied successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@msg, 16, 1);
END CATCH;
GO