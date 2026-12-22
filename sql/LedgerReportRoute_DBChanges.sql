/*
    Ledger Report route - seed
    --------------------------
    Adds the Ledger Report page (/LedgerReport) under
    "Sales Reports & Analytics > Financial & Accounting Reports"
    and grants it to the admin group (4016), mirroring the other
    accounting report seeds.

    Idempotent: safe to run more than once.
*/

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @parentRouteId INT =
        (SELECT TOP 1 RouteId
         FROM dbo.Routes
         WHERE RouteName = N'Financial & Accounting Reports'
           AND IsActive = 1
         ORDER BY RouteId);

    IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RoutePath = N'/LedgerReport')
    BEGIN
        INSERT dbo.Routes (RouteName, RoutePath, ParentRouteId, Icon, SortOrder, IsMenuItem, IsActive)
        VALUES (N'Ledger Report', N'/LedgerReport', @parentRouteId, N'menu_book', 6, 1, 1);
    END
    ELSE
    BEGIN
        UPDATE dbo.Routes
        SET RouteName     = N'Ledger Report',
            ParentRouteId = ISNULL(@parentRouteId, ParentRouteId),
            IsActive      = 1,
            IsMenuItem    = 1
        WHERE RoutePath = N'/LedgerReport';
    END

    -- Grant the route to the admin group (4016) and the branch role groups.
    -- The page itself pins non system-group users to their own store.
    INSERT dbo.GroupRoutePermissions (GroupId, RouteId)
    SELECT g.GroupId, r.RouteId
    FROM dbo.Routes r
    CROSS JOIN (VALUES (4016), (5016), (5017), (5018)) g(GroupId)
    WHERE r.RoutePath = N'/LedgerReport'
      AND NOT EXISTS (
            SELECT 1
            FROM dbo.GroupRoutePermissions x
            WHERE x.GroupId = g.GroupId AND x.RouteId = r.RouteId
      );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT r.RouteId, r.RouteName, r.RoutePath, r.ParentRouteId, r.SortOrder, r.IsMenuItem, r.IsActive,
       (SELECT COUNT(*) FROM dbo.GroupRoutePermissions p WHERE p.RouteId = r.RouteId) AS GrantedGroups
FROM dbo.Routes r
WHERE r.RoutePath = N'/LedgerReport';
