-- =========================================================================
-- Routes_MenuModel_DBChanges.sql  (T5.1)
-- Extends Routes into a menu definition table. Idempotent.
-- =========================================================================
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF COL_LENGTH('dbo.Routes', 'RouteKey') IS NULL
    ALTER TABLE dbo.Routes ADD RouteKey NVARCHAR(100) NULL;
GO
IF COL_LENGTH('dbo.Routes', 'ParentRouteId') IS NULL
    ALTER TABLE dbo.Routes ADD ParentRouteId INT NULL;
GO
IF COL_LENGTH('dbo.Routes', 'Icon') IS NULL
    ALTER TABLE dbo.Routes ADD Icon NVARCHAR(50) NULL;
GO
IF COL_LENGTH('dbo.Routes', 'SortOrder') IS NULL
    ALTER TABLE dbo.Routes ADD SortOrder INT NOT NULL CONSTRAINT DF_Routes_SortOrder DEFAULT 0;
GO
IF COL_LENGTH('dbo.Routes', 'IsMenuItem') IS NULL
    ALTER TABLE dbo.Routes ADD IsMenuItem BIT NOT NULL CONSTRAINT DF_Routes_IsMenuItem DEFAULT 1;
GO
IF COL_LENGTH('dbo.Routes', 'MenuTitle') IS NULL
    ALTER TABLE dbo.Routes ADD MenuTitle NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.Routes', 'MenuDescription') IS NULL
    ALTER TABLE dbo.Routes ADD MenuDescription NVARCHAR(400) NULL;
GO
IF COL_LENGTH('dbo.Routes', 'SearchTags') IS NULL
    ALTER TABLE dbo.Routes ADD SearchTags NVARCHAR(400) NULL;
GO
IF COL_LENGTH('dbo.Routes', 'IsNew') IS NULL
    ALTER TABLE dbo.Routes ADD IsNew BIT NOT NULL CONSTRAINT DF_Routes_IsNew DEFAULT 0;
GO
IF COL_LENGTH('dbo.Routes', 'IsUpdated') IS NULL
    ALTER TABLE dbo.Routes ADD IsUpdated BIT NOT NULL CONSTRAINT DF_Routes_IsUpdated DEFAULT 0;
GO
IF COL_LENGTH('dbo.Routes', 'IsPro') IS NULL
    ALTER TABLE dbo.Routes ADD IsPro BIT NOT NULL CONSTRAINT DF_Routes_IsPro DEFAULT 0;
GO

-- Allow NULL RoutePath for category rows.
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.Routes') AND name='RoutePath' AND is_nullable=0)
    ALTER TABLE dbo.Routes ALTER COLUMN RoutePath NVARCHAR(400) NULL;
GO

-- Parent FK.
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_Routes_Parent')
    ALTER TABLE dbo.Routes ADD CONSTRAINT FK_Routes_Parent
        FOREIGN KEY (ParentRouteId) REFERENCES dbo.Routes(RouteId);
GO

-- Unique indexes (filtered).
-- Non-unique index (duplicates exist for /ColorsList, /PurchaseDraftList).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Routes_RoutePath' AND object_id=OBJECT_ID('dbo.Routes'))
    CREATE INDEX IX_Routes_RoutePath ON dbo.Routes(RoutePath) WHERE RoutePath IS NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Routes_RouteKey' AND object_id=OBJECT_ID('dbo.Routes'))
    CREATE INDEX IX_Routes_RouteKey ON dbo.Routes(RouteKey) WHERE RouteKey IS NOT NULL;
GO
