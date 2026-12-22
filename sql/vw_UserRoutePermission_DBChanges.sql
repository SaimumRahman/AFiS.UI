-- =========================================================================
-- vw_UserRoutePermission_DBChanges.sql  (T6.1)
-- Single authorization predicate used by both the menu and the API.
-- Idempotent. Target: AFiSDb
-- =========================================================================
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.vw_UserRoutePermission', 'V') IS NOT NULL
    DROP VIEW dbo.vw_UserRoutePermission;
GO

CREATE VIEW dbo.vw_UserRoutePermission AS
-- Non-admin: only granted routes.
SELECT
    ug.UserId,
    r.RouteId,
    r.RouteKey,
    r.RoutePath,
    a.ActionKey
FROM dbo.UserGroups ug
JOIN dbo.GroupsRole gr ON gr.GroupId = ug.GroupId
JOIN dbo.GroupRoutePermissions grp ON grp.GroupId = ug.GroupId
JOIN dbo.Routes r ON r.RouteId = grp.RouteId AND r.IsActive = 1
LEFT JOIN dbo.GroupActionPermissions gap ON gap.GroupId = ug.GroupId AND gap.RouteId = r.RouteId
LEFT JOIN dbo.Actions a ON a.ActionId = gap.ActionId
WHERE gr.IsSystem = 0

UNION ALL

-- Admin (system group): every active route, every action.
SELECT
    ug.UserId,
    r.RouteId,
    r.RouteKey,
    r.RoutePath,
    a.ActionKey
FROM dbo.UserGroups ug
JOIN dbo.GroupsRole gr ON gr.GroupId = ug.GroupId
CROSS JOIN dbo.Routes r
LEFT JOIN dbo.Actions a ON 1 = 1
WHERE gr.IsSystem = 1
  AND r.IsActive = 1;
GO