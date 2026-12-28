/*
 * Stock Audit module - schema, config, sequences, route and permissions
 * ==========================================================================
 * Idempotent, single transaction, XACT_ABORT. Only additive objects.
 * ==========================================================================
 */

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    /* ---------- Designations for audit roles ---------- */
    IF NOT EXISTS (SELECT 1 FROM dbo.Designations WHERE Name = N'Counter')
        INSERT INTO dbo.Designations (Name) VALUES (N'Counter');
    IF NOT EXISTS (SELECT 1 FROM dbo.Designations WHERE Name = N'Operation Manager')
        INSERT INTO dbo.Designations (Name) VALUES (N'Operation Manager');
    IF NOT EXISTS (SELECT 1 FROM dbo.Designations WHERE Name = N'Director / MD')
        INSERT INTO dbo.Designations (Name) VALUES (N'Director / MD');

    /* ---------- Config (approval limit etc.) ---------- */
    IF OBJECT_ID(N'dbo.sa_config', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_config (
            [key]   NVARCHAR(64) NOT NULL PRIMARY KEY,
            [value] NVARCHAR(256) NOT NULL,
            updated_at DATETIME NOT NULL DEFAULT GETDATE(),
            updated_by INT NULL
        );
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.sa_config WHERE [key] = N'AuditApprovalLimit')
        INSERT INTO dbo.sa_config ([key], [value]) VALUES (N'AuditApprovalLimit', N'5000');

    /* ---------- Purchase lots (PR) ---------- */
    IF OBJECT_ID(N'dbo.sa_stock_lot', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_stock_lot (
            LotId        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            StoreId      INT NOT NULL,
            ItemId       INT NOT NULL,
            PurchaseItemId INT NULL,
            PurchaseDate DATETIME NOT NULL,
            ReceivedQty  DECIMAL(18,4) NOT NULL,
            RemainingQty DECIMAL(18,4) NOT NULL,
            UnitCost     DECIMAL(18,4) NOT NULL,
            CreatedAt    DATETIME NOT NULL DEFAULT GETDATE(),
            CONSTRAINT FK_sa_stock_lot_Store FOREIGN KEY (StoreId) REFERENCES dbo.Stores(Id),
            CONSTRAINT FK_sa_stock_lot_Item FOREIGN KEY (ItemId) REFERENCES dbo.Items(Id)
        );
        CREATE NONCLUSTERED INDEX IX_sa_stock_lot_ItemStore ON dbo.sa_stock_lot (ItemId, StoreId, PurchaseDate);
    END

    /* ---------- Non-sellable stock ---------- */
    IF OBJECT_ID(N'dbo.sa_nonsellable_stock', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_nonsellable_stock (
            Id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            StoreId     INT NOT NULL,
            ItemId      INT NOT NULL,
            Status      NVARCHAR(16) NOT NULL, -- Damaged / NeedWash / Other
            Qty         DECIMAL(18,4) NOT NULL,
            AuditLineId INT NULL,
            Note        NVARCHAR(500) NULL,
            CreatedAt   DATETIME NOT NULL DEFAULT GETDATE(),
            CreatedBy   INT NULL,
            CONSTRAINT FK_sa_nonsellable_Store FOREIGN KEY (StoreId) REFERENCES dbo.Stores(Id),
            CONSTRAINT FK_sa_nonsellable_Item FOREIGN KEY (ItemId) REFERENCES dbo.Items(Id),
            CONSTRAINT CK_sa_nonsellable_Status CHECK (Status IN (N'Damaged', N'NeedWash', N'Other'))
        );
    END

    /* ---------- Audit number sequence ---------- */
    IF OBJECT_ID(N'dbo.sa_audit_number', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_audit_number (
            [year]     INT NOT NULL PRIMARY KEY,
            next_seq   INT NOT NULL
        );
    END

    /* ---------- Voucher serial sequence (per branch per month) ---------- */
    IF OBJECT_ID(N'dbo.sa_voucher_seq', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_voucher_seq (
            StoreId INT NOT NULL,
            [year]  INT NOT NULL,
            [month] INT NOT NULL,
            next_serial INT NOT NULL,
            CONSTRAINT PK_sa_voucher_seq PRIMARY KEY (StoreId, [year], [month]),
            CONSTRAINT FK_sa_voucher_seq_Store FOREIGN KEY (StoreId) REFERENCES dbo.Stores(Id)
        );
    END

    /* ---------- Audit header ---------- */
    IF OBJECT_ID(N'dbo.sa_audit_header', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_audit_header (
            AuditId     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            AuditNo     VARCHAR(20) NOT NULL UNIQUE,
            StoreId     INT NOT NULL,
            BranchCode  VARCHAR(10) NOT NULL,
            Status      VARCHAR(20) NOT NULL,
            ScopeGroupId   INT NULL,
            ScopeProductId INT NULL,   -- SubGroups.Id (product)
            ScopeSubId     INT NULL,   -- Designs.Id (sub-product)
            StartedBy   INT NOT NULL,
            StartedAt   DATETIME NOT NULL DEFAULT GETDATE(),
            SubmittedAt DATETIME NULL,
            ClosedAt    DATETIME NULL,
            VoucherNo   VARCHAR(30) NULL,
            VoucherBy   INT NULL,
            VoucherAt   DATETIME NULL,
            RejectReason NVARCHAR(500) NULL,
            RejectedBy  INT NULL,
            RejectedAt  DATETIME NULL,
            CONSTRAINT FK_sa_audit_header_Store FOREIGN KEY (StoreId) REFERENCES dbo.Stores(Id),
            CONSTRAINT CK_sa_audit_header_Status CHECK (Status IN (N'counting',N'with_manager',N'with_director',N'approved',N'rejected'))
        );
        CREATE NONCLUSTERED INDEX IX_sa_audit_header_StoreStatus ON dbo.sa_audit_header (StoreId, Status);
    END

    /* One open audit per branch (counting/with_manager/with_director) */
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_sa_audit_header_OneOpenPerStore' AND object_id = OBJECT_ID(N'dbo.sa_audit_header'))
        CREATE UNIQUE INDEX UX_sa_audit_header_OneOpenPerStore
            ON dbo.sa_audit_header (StoreId)
            WHERE Status IN ('counting', 'with_manager', 'with_director');

    /* ---------- Audit line (snapshot at first count) ---------- */
    IF OBJECT_ID(N'dbo.sa_audit_line', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_audit_line (
            LineId       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            AuditId      INT NOT NULL,
            ItemId       INT NOT NULL,
            ItemCode     NVARCHAR(64) NULL,
            ItemName     NVARCHAR(256) NOT NULL,
            GroupId      INT NULL,
            SubGroupId   INT NULL,
            DesignId     INT NULL,
            SystemQty    DECIMAL(18,4) NOT NULL,
            SystemCost   DECIMAL(18,4) NOT NULL,  -- snapshot cost per unit
            CountedQty   DECIMAL(18,4) NULL,
            DamagedQty   DECIMAL(18,4) NOT NULL DEFAULT 0,
            NeedWashQty  DECIMAL(18,4) NOT NULL DEFAULT 0,
            OtherQty     DECIMAL(18,4) NOT NULL DEFAULT 0,
            OtherNote    NVARCHAR(500) NULL,
            FirstCountedAt DATETIME NULL,
            FirstCountedBy INT NULL,
            IsRecalled   BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_sa_audit_line_Header FOREIGN KEY (AuditId) REFERENCES dbo.sa_audit_header(AuditId) ON DELETE CASCADE,
            CONSTRAINT FK_sa_audit_line_Item FOREIGN KEY (ItemId) REFERENCES dbo.Items(Id),
            CONSTRAINT UQ_sa_audit_line_AuditItem UNIQUE (AuditId, ItemId)
        );
        CREATE NONCLUSTERED INDEX IX_sa_audit_line_Audit ON dbo.sa_audit_line (AuditId);
    END

    /* ---------- Recount history (immutable) ---------- */
    IF OBJECT_ID(N'dbo.sa_audit_line_history', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_audit_line_history (
            HistoryId   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            LineId      INT NOT NULL,
            AuditId     INT NOT NULL,
            CountedBy   INT NOT NULL,
            CountedQty  DECIMAL(18,4) NOT NULL,
            DamagedQty  DECIMAL(18,4) NOT NULL DEFAULT 0,
            NeedWashQty DECIMAL(18,4) NOT NULL DEFAULT 0,
            OtherQty    DECIMAL(18,4) NOT NULL DEFAULT 0,
            OtherNote   NVARCHAR(500) NULL,
            CountedAt   DATETIME NOT NULL DEFAULT GETDATE(),
            CONSTRAINT FK_sa_audit_line_history_Line FOREIGN KEY (LineId) REFERENCES dbo.sa_audit_line(LineId)
        );
    END

    /* ---------- Append-only audit log ---------- */
    IF OBJECT_ID(N'dbo.sa_audit_log', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sa_audit_log (
            LogId     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            AuditId   INT NOT NULL,
            UserId    INT NOT NULL,
            Role      NVARCHAR(32) NOT NULL,
            Action    NVARCHAR(64) NOT NULL,
            Detail    NVARCHAR(1000) NULL,
            [Time]    DATETIME NOT NULL DEFAULT GETDATE(),
            CONSTRAINT FK_sa_audit_log_Header FOREIGN KEY (AuditId) REFERENCES dbo.sa_audit_header(AuditId) ON DELETE CASCADE
        );
        CREATE NONCLUSTERED INDEX IX_sa_audit_log_Audit ON dbo.sa_audit_log (AuditId, [Time]);
    END

    /* ---------- Route + permissions ---------- */
    IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteId = 2216)
    BEGIN
        SET IDENTITY_INSERT dbo.Routes ON;
        INSERT INTO dbo.Routes (RouteId, RouteName, RoutePath, Icon, SortOrder, IsMenuItem, ParentRouteId, IsActive, MenuTitle)
        VALUES (2216, 'Stock Audit', '/StockAudit', 'inventory', 40, 1, 2176, 1, 'Stock Audit');
        SET IDENTITY_INSERT dbo.Routes OFF;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2216 AND GroupId = 4016)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (4016, 2216);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2216 AND GroupId = 5016)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5016, 2216);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2216 AND GroupId = 5017)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5017, 2216);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2216 AND GroupId = 5018)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5018, 2216);

    COMMIT TRAN;
    PRINT 'StockAudit_DBChanges.sql applied successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@msg, 16, 1);
END CATCH;
GO
