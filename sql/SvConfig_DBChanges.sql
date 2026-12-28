/*
 * SV Config - schema, route and permissions
 * ==========================================================================
 * Purpose:
 *   One SV Amount per store + year + month, split into a daily amount per
 *   calendar day. See AGENTS.md / docs/sv-config for business rules.
 *
 * Deployment:
 *   1. Run this script against the target AFiS database (Fiaz_Dev / AFiSDb).
 *   2. Rebuild + deploy API and UI.
 *
 * Rules honoured:
 *   - Idempotent: safe to run more than once.
 *   - Single transaction with XACT_ABORT.
 *   - No existing table is altered beyond adding the new tables/routes.
 *   - Does not rename any existing taxed objects (see naming rule).
 * ==========================================================================
 */

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    /* ---------- sv_config ---------- */
    IF OBJECT_ID(N'dbo.sv_config', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sv_config (
            id          INT IDENTITY(1,1) NOT NULL,
            store_id    INT               NOT NULL,
            [year]      INT               NOT NULL,
            [month]     INT               NOT NULL,
            sv_amount   DECIMAL(14,2)     NOT NULL,
            created_at  DATETIME          NOT NULL CONSTRAINT DF_sv_config_created_at DEFAULT (GETDATE()),
            updated_at  DATETIME          NOT NULL CONSTRAINT DF_sv_config_updated_at DEFAULT (GETDATE()),
            CONSTRAINT PK_sv_config PRIMARY KEY CLUSTERED (id),
            CONSTRAINT FK_sv_config_store FOREIGN KEY (store_id) REFERENCES dbo.Stores(Id),
            CONSTRAINT CK_sv_config_month CHECK ([month] BETWEEN 1 AND 12),
            CONSTRAINT CK_sv_config_year  CHECK ([year]  BETWEEN 1900 AND 2100),
            CONSTRAINT CK_sv_config_amount CHECK (sv_amount >= 0),
            CONSTRAINT UQ_sv_config_store_year_month UNIQUE (store_id, [year], [month])
        );
    END

    /* ---------- sv_config_day ---------- */
    IF OBJECT_ID(N'dbo.sv_config_day', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sv_config_day (
            id            INT IDENTITY(1,1) NOT NULL,
            sv_config_id  INT               NOT NULL,
            [day]         INT               NOT NULL,
            amount        DECIMAL(14,2)     NOT NULL,
            CONSTRAINT PK_sv_config_day PRIMARY KEY CLUSTERED (id),
            CONSTRAINT FK_sv_config_day_config FOREIGN KEY (sv_config_id)
                REFERENCES dbo.sv_config(id) ON DELETE CASCADE,
            CONSTRAINT CK_sv_config_day_day    CHECK ([day] BETWEEN 1 AND 31),
            CONSTRAINT CK_sv_config_day_amount CHECK (amount >= 0),
            CONSTRAINT UQ_sv_config_day_config_day UNIQUE (sv_config_id, [day])
        );
    END

    /* ---------- sv_config_log ---------- */
    IF OBJECT_ID(N'dbo.sv_config_log', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.sv_config_log (
            id            INT IDENTITY(1,1) NOT NULL,
            sv_config_id  INT               NOT NULL,
            user_id       INT               NOT NULL,
            user_name     NVARCHAR(100)     NOT NULL,
            saved_at      DATETIME          NOT NULL CONSTRAINT DF_sv_config_log_saved_at DEFAULT (GETDATE()),
            CONSTRAINT PK_sv_config_log PRIMARY KEY CLUSTERED (id),
            CONSTRAINT FK_sv_config_log_config FOREIGN KEY (sv_config_id)
                REFERENCES dbo.sv_config(id) ON DELETE CASCADE
        );
        CREATE NONCLUSTERED INDEX IX_sv_config_log_config_saved
            ON dbo.sv_config_log (sv_config_id, saved_at DESC);
    END

    /* ---------- Route + permissions ---------- */
    IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteId = 2214)
    BEGIN
        SET IDENTITY_INSERT dbo.Routes ON;
        INSERT INTO dbo.Routes (RouteId, RouteName, RoutePath, Icon, SortOrder, IsMenuItem, ParentRouteId, IsActive, MenuTitle)
        VALUES (2214, 'SV Config', '/SvConfig', 'settings', 50, 1, 2204, 1, 'SV Config');
        SET IDENTITY_INSERT dbo.Routes OFF;
    END

    -- Grant to all four role groups
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2214 AND GroupId = 4016)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (4016, 2214);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2214 AND GroupId = 5016)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5016, 2214);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2214 AND GroupId = 5017)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5017, 2214);
    IF NOT EXISTS (SELECT 1 FROM dbo.GroupRoutePermissions WHERE RouteId = 2214 AND GroupId = 5018)
        INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId) VALUES (5018, 2214);

    COMMIT TRAN;
    PRINT 'SvConfig_DBChanges.sql applied successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@msg, 16, 1);
END CATCH;
GO
'@; $q | & $cmd -S "144.79.133.21,1534" -d Fiaz_Dev -U sa -P "S@1full@h12145" -b -W -s"|" 2>&1 | Out-String -Width 4000