-- Missing active AFiS routes and permissions found by the Playwright smoke test.
-- Legacy Parcel approval pages are intentionally excluded: that module is not an AFiS workflow.
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;
GO

DECLARE @RouteSeed TABLE
(
    RouteName   NVARCHAR(200) NOT NULL,
    RoutePath   NVARCHAR(300) NOT NULL,
    AccessClass VARCHAR(20)   NOT NULL
);

INSERT @RouteSeed (RouteName, RoutePath, AccessClass)
VALUES
    (N'Actions',                 N'/ActionList',                              'Operational'),
    (N'Banks',                   N'/BanksList',                              'Operational'),
    (N'Collection Summary',      N'/CollectionSummaryReport',                'Admin'),
    (N'Cost Center Add',         N'/CostCenterAdd',                          'Accounting'),
    (N'Cost Center Edit',        N'/CostCenterAdd/{Id:int}',                 'Accounting'),
    (N'Cost Centers',            N'/CostCenterList',                         'Accounting'),
    (N'Coupon Type Add',         N'/CouponTypeAdd',                          'Operational'),
    (N'Coupon Type Edit',        N'/CouponTypeAdd/{Id:int}',                 'Operational'),
    (N'Coupon Types',            N'/CouponTypeList',                         'Operational'),
    (N'Customer Sales Report',   N'/CustomerSalesReport',                    'Admin'),
    (N'Group Route Permissions', N'/GroupRoutePermissionList',               'Operational'),
    (N'Item Statement',          N'/ItemStatement',                          'Admin'),
    (N'Item Transfer Edit',      N'/ItemTransferEntry/Edit/{Id:int}',        'Transfer'),
    (N'Routes',                  N'/RouteList',                              'Operational'),
    (N'Sale Analysis Report',    N'/SaleAnalysisReport',                     'Admin'),
    (N'Sales & Booking Report',  N'/SalesBookingReport',                     'Admin'),
    (N'Sales Comparison Report', N'/SalesComparisonReport',                  'Admin'),
    (N'SMS Log',                 N'/SmsLog',                                 'Admin'),
    (N'SMS Settings',            N'/SmsSettings',                            'Admin'),
    (N'Stock Aging Report',      N'/StockAgingReport',                       'Admin'),
    (N'Audit Log',               N'/AuditLog',                               'Admin');

INSERT dbo.Routes (RouteName, RoutePath, IsActive)
SELECT s.RouteName, s.RoutePath, 1
FROM @RouteSeed s
WHERE NOT EXISTS (SELECT 1 FROM dbo.Routes r WHERE r.RoutePath = s.RoutePath);

INSERT dbo.GroupRoutePermissions (GroupId, RouteId)
SELECT gr.GroupId, r.RouteId
FROM @RouteSeed s
JOIN dbo.Routes r ON r.RoutePath = s.RoutePath
JOIN dbo.GroupsRole gr
  ON (s.AccessClass = 'Admin'        AND ISNULL(gr.IsSystem, 0) = 1)
  OR (s.AccessClass = 'Accounting'   AND gr.GroupId IN (4016, 5016, 5018))
  OR (s.AccessClass = 'Operational'  AND gr.GroupId IN (3005, 3006, 3007, 3008, 3014, 4014, 5016, 4016))
  OR (s.AccessClass = 'Transfer'     AND gr.GroupId IN (3004, 3005, 3006, 3007, 3008, 3010, 3014, 4014, 4015, 4016, 5016, 5017, 5018))
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.GroupRoutePermissions x
    WHERE x.GroupId = gr.GroupId AND x.RouteId = r.RouteId
);

SELECT r.RoutePath, s.AccessClass,
       STRING_AGG(CAST(gp.GroupId AS varchar(10)), ',') AS GroupIds
FROM @RouteSeed s
JOIN dbo.Routes r ON r.RoutePath = s.RoutePath
LEFT JOIN dbo.GroupRoutePermissions gp ON gp.RouteId = r.RouteId
GROUP BY r.RoutePath, s.AccessClass
ORDER BY r.RoutePath;
GO

PRINT 'MissingActiveRoutes_DBChanges.sql complete.';
GO
