-- =========================================================================
-- PermissionConstraints_DBChanges.sql  (T7.1)
-- Unique indexes + FKs for GroupRoutePermissions and GroupActionPermissions.
-- Run GroupRoutePermissions_Deduplicate_DBChanges.sql FIRST.
-- Idempotent. Target: AFiSDb
-- =========================================================================
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- Dedupe GroupActionPermissions (keep lowest Id per GroupId/RouteId/ActionId).
WITH d AS (
    SELECT Id, ROW_NUMBER() OVER (PARTITION BY GroupId, RouteId, ActionId ORDER BY Id) AS rn
    FROM dbo.GroupActionPermissions
)
DELETE FROM dbo.GroupActionPermissions WHERE Id IN (SELECT Id FROM d WHERE rn > 1);
GO

-- Unique indexes
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UQ_GroupRoutePermissions' AND object_id=OBJECT_ID('dbo.GroupRoutePermissions'))
    CREATE UNIQUE INDEX UQ_GroupRoutePermissions ON dbo.GroupRoutePermissions(GroupId, RouteId);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UQ_GroupActionPermissions' AND object_id=OBJECT_ID('dbo.GroupActionPermissions'))
    CREATE UNIQUE INDEX UQ_GroupActionPermissions ON dbo.GroupActionPermissions(GroupId, RouteId, ActionId);
GO

-- FKs (only if not already present)
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_GRP_Route')
    ALTER TABLE dbo.GroupRoutePermissions ADD CONSTRAINT FK_GRP_Route
        FOREIGN KEY (RouteId) REFERENCES dbo.Routes(RouteId) ON DELETE CASCADE;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_GAP_Route')
    ALTER TABLE dbo.GroupActionPermissions ADD CONSTRAINT FK_GAP_Route
        FOREIGN KEY (RouteId) REFERENCES dbo.Routes(RouteId) ON DELETE CASCADE;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_GAP_Action')
    ALTER TABLE dbo.GroupActionPermissions ADD CONSTRAINT FK_GAP_Action
        FOREIGN KEY (ActionId) REFERENCES dbo.Actions(ActionId) ON DELETE CASCADE;
GO