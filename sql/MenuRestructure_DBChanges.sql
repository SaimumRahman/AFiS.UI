/*
    Menu restructuring
    ------------------
    Deployment order:
      1. Run this script against the target AFiS database.
      2. Rebuild + deploy the UI (page titles/headers were renamed).
      3. No API change and no app-pool recycle is required for the menu itself.

    What this does
    --------------
      * Creates the new menu categories/sub-categories.
      * Renames menu labels (RouteName + MenuTitle stay in sync).
      * Reparents existing routes and resets SortOrder so the sidebar matches
        the approved specification.
      * Retires duplicate / unused menu entries.
      * Grants every new category to the four role groups (4016 Admin,
        5016 HO User, 5017 Branch User, 5018 Inventory & Accounts).

    Rules honoured
    --------------
      * No page/route is deleted: retired entries are only hidden
        (IsMenuItem = 0 AND IsActive = 0). Every route row is retained.
      * Retiring a parent also retires its children. The menu API re-adds a
        parent row for any permitted child ("ensure parents are included"), so
        deactivating only the parent would let it reappear.
      * RouteId 1 ("/" Dashboard) is retired because "/" is now the login page
        (LoginUser.razor owns @page "/"). RouteId 48 (/Dashboard) is the menu item.
      * Idempotent: every insert is guarded by RouteId, every update is a
        full-value assignment. Re-running changes nothing.

    Review the final tree in the report at the bottom of this script.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

BEGIN TRANSACTION;

/* ---------------------------------------------------------------------------
   1. New category / sub-category nodes (RouteId 2200-2212)
   --------------------------------------------------------------------------- */
SET IDENTITY_INSERT dbo.Routes ON;

INSERT INTO dbo.Routes
    (RouteId, RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon,
     SortOrder, IsMenuItem, MenuTitle, IsNew, IsUpdated, IsPro)
SELECT
    v.RouteId, v.RouteName, NULL, 1, v.RouteKey, v.ParentRouteId, v.Icon,
    v.SortOrder, 1, v.RouteName, 0, 0, 0
FROM (VALUES
    (2200, N'Sales & Expense',              N'CAT:Sales & Expense:0',              NULL, N'point_of_sale',  4),
    (2201, N'Procurement & Suppliers',      N'CAT:Procurement & Suppliers:0',      NULL, N'shopping_cart',  8),
    (2202, N'Sales Reports & Analytics',    N'CAT:Sales Reports & Analytics:0',    NULL, N'assessment',    11),
    (2203, N'Analytical Reports',           N'CAT:Analytical Reports:0',           NULL, N'insights',      12),
    (2204, N'Organization & Administration',N'CAT:Organization & Administration:0',NULL, N'corporate_fare',13),
    (2205, N'Customers & Loyalty',          N'CAT:Customers & Loyalty:1',          2183, N'people',         1),
    (2206, N'Products & Catalog',           N'CAT:Products & Catalog:2',           2176, N'category',       2),
    (2207, N'Suppliers & Payables',         N'CAT:Suppliers & Payables:2',         2201, N'storefront',     2),
    (2208, N'Daily Vouchers & Cash',        N'CAT:Daily Vouchers & Cash:3',        2182, N'receipt_long',   1),
    (2209, N'Chart & Master Setup',         N'CAT:Chart & Master Setup:3',         2182, N'account_balance',2),
    (2210, N'Sales & Collection Reports',   N'CAT:Sales & Collection Reports:3',  2202, N'assessment',     1),
    (2211, N'Booking Reports',              N'CAT:Booking Reports:3',              2202, N'event_note',     2),
    (2212, N'HR Setup',                     N'CAT:HR Setup:4',                     2204, N'badge',          2)
) AS v (RouteId, RouteName, RouteKey, ParentRouteId, Icon, SortOrder)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Routes r WHERE r.RouteId = v.RouteId);

SET IDENTITY_INSERT dbo.Routes OFF;

/* ---------------------------------------------------------------------------
   2. Renames (RouteName and MenuTitle are kept identical)
   --------------------------------------------------------------------------- */
UPDATE r
SET RouteName = v.NewName, MenuTitle = v.NewName
FROM dbo.Routes r
INNER JOIN (VALUES
    (2176, N'Catalog & Inventory'),
    (2179, N'Stock Transfers'),
    (2174, N'Discounts & Promotions'),
    (2182, N'Accounting Transaction'),
    (2188, N'System & Logs'),
    (2185, N'Financial & Accounting Reports'),
    (2184, N'Stock Report'),
    (1146, N'Day-End Closing'),
    (1117, N'Expense Entry'),
    (1137, N'Customer Management'),
    (1141, N'MFS / POS Setup'),
    (2153, N'Bank Account'),
    (1140, N'Verify Expense'),
    (12,   N'Receive Transfer'),
    (2168, N'Sales Comparison Report')
) AS v (RouteId, NewName) ON r.RouteId = v.RouteId;

/* ---------------------------------------------------------------------------
   3. Reparent + sort order
   --------------------------------------------------------------------------- */
UPDATE r
SET ParentRouteId = v.ParentRouteId, SortOrder = v.SortOrder
FROM dbo.Routes r
INNER JOIN (VALUES
    /* top level */
    (48,   CAST(NULL AS int), 1),   -- Dashboard (/Dashboard)
    (1152, NULL,  2),               -- Admin MD Dashboard (kept, per decision)
    (1151, NULL,  3),               -- To-Do List Dashboard (moved out of HR)
    (2200, NULL,  4),               -- Sales & Expense
    (2175, NULL,  5),               -- Human Resources
    (2183, NULL,  6),               -- CRM
    (2176, NULL,  7),               -- Catalog & Inventory
    (2201, NULL,  8),               -- Procurement & Suppliers
    (2182, NULL,  9),               -- Accounting Transaction
    (2184, NULL, 10),               -- Stock Report
    (2202, NULL, 11),               -- Sales Reports & Analytics
    (2203, NULL, 12),               -- Analytical Reports
    (2204, NULL, 13),               -- Organization & Administration

    /* Sales & Expense */
    (116,  2200, 1),                -- POS
    (1117, 2200, 2),                -- Expense Entry
    (1146, 2200, 3),                -- Day-End Closing

    /* Human Resources */
    (4,    2175, 1),                -- Employees

    /* CRM */
    (2205, 2183, 1),                -- Customers & Loyalty
    (2174, 2183, 2),                -- Discounts & Promotions

    /* Customers & Loyalty */
    (1137, 2205, 1),                -- Customer Management
    (106,  2205, 2),                -- Membership Types (moved from HR)

    /* Discounts & Promotions */
    (107,  2174, 1),                -- General Discount
    (108,  2174, 2),                -- Coupons

    /* Catalog & Inventory */
    (2179, 2176, 1),                -- Stock Transfers
    (2206, 2176, 2),                -- Products & Catalog

    /* Stock Transfers */
    (109,  2179, 1),                -- Requisition
    (16,   2179, 2),                -- Items Transfer List
    (11,   2179, 3),                -- Undispatched Transfer List
    (12,   2179, 4),                -- Receive Transfer

    /* Products & Catalog */
    (37,   2206, 1),                -- Items (moved up out of Item Attributes)
    (21,   2206, 2),                -- Stock Opening
    (20,   2206, 3),                -- Barcode Print (moved from Purchases)
    (2177, 2206, 4),                -- Item Attributes

    /* Item Attributes */
    (33,   2177, 1),                -- Groups
    (34,   2177, 2),                -- SubGroups
    (35,   2177, 3),                -- Designs
    (38,   2177, 4),                -- Sizes
    (36,   2177, 5),                -- Measurement Units

    /* Procurement & Suppliers */
    (2178, 2201, 1),                -- Purchases
    (2207, 2201, 2),                -- Suppliers & Payables

    /* Purchases */
    (14,   2178, 1),                -- Purchase Entry
    (18,   2178, 2),                -- Purchase Drafts
    (1134, 2178, 3),                -- Purchase Detail Report (moved from Stock Reports)

    /* Suppliers & Payables */
    (22,   2207, 1),                -- Suppliers
    (23,   2207, 2),                -- Supplier Payments
    (24,   2207, 3),                -- Supplier Ledger
    (25,   2207, 4),                -- Supplier Outstanding

    /* Accounting Transaction */
    (2208, 2182, 1),                -- Daily Vouchers & Cash
    (2209, 2182, 2),                -- Chart & Master Setup

    /* Daily Vouchers & Cash */
    (1140, 2208, 1),                -- Verify Expense
    (1148, 2208, 2),                -- POS / MFS Settlement
    (1147, 2208, 3),                -- Contra Entry
    (1149, 2208, 4),                -- Cash Swap
    (1150, 2208, 5),                -- Branch Loan
    (1144, 2208, 6),                -- Manual Journal

    /* Chart & Master Setup */
    (1120, 2209, 1),                -- Chart of Accounts
    (1141, 2209, 2),                -- MFS / POS Setup
    (2153, 2209, 3),                -- Bank Account
    (1121, 2209, 4),                -- Opening Balance

    /* Stock Report */
    (7,    2184, 1),                -- Current Stock Report
    (17,   2184, 2),                -- Stock Ledger
    (2163, 2184, 3),                -- Item Statement
    (2171, 2184, 4),                -- Stock Aging Report

    /* Sales Reports & Analytics */
    (2210, 2202, 1),                -- Sales & Collection Reports
    (2211, 2202, 2),                -- Booking Reports
    (2185, 2202, 3),                -- Financial & Accounting Reports

    /* Sales & Collection Reports */
    (2154, 2210, 1),                -- Collection Summary
    (1132, 2210, 2),                -- Invoice-wise Sale Summary
    (1133, 2210, 3),                -- Pay Type-wise Sales - Details
    (1130, 2210, 4),                -- Group-wise Sales Summary
    (1131, 2210, 5),                -- Group-wise Sales - Details
    (2161, 2210, 6),                -- Customer-wise Sales Report
    (1128, 2210, 7),                -- Customer-wise Sales - Detail
    (1136, 2210, 8),                -- Salesman-wise Summary
    (1135, 2210, 9),                -- Salesman-wise Detailed
    (1129, 2210, 10),               -- Exchange Report

    /* Booking Reports */
    (2167, 2211, 1),                -- Sales & Booking Report
    (1127, 2211, 2),                -- Booking Report

    /* Financial & Accounting Reports */
    (1126, 2185, 1),                -- Profit / Loss Report (moved from Stock Reports)
    (1122, 2185, 2),                -- Trial Balance
    (1123, 2185, 3),                -- General Ledger
    (1124, 2185, 4),                -- Party Balance
    (1125, 2185, 5),                -- Balance Rollup

    /* Analytical Reports */
    (2166, 2203, 1),                -- Sale Analysis Report
    (2168, 2203, 2),                -- Sales Comparison Report

    /* Organization & Administration */
    (2173, 2204, 1),                -- Company Setup
    (2212, 2204, 2),                -- HR Setup
    (2186, 2204, 3),                -- Security & Access
    (2188, 2204, 4),                -- System & Logs

    /* Company Setup */
    (2,    2173, 1),                -- Companies
    (3,    2173, 2),                -- Branches
    (2157, 2173, 3),                -- Cost Centers

    /* HR Setup */
    (5,    2212, 1),                -- Designations
    (6,    2212, 2),                -- Work Shifts

    /* Security & Access */
    (28,   2186, 1),                -- Group Roles
    (29,   2186, 2),                -- User Group Assignment
    (30,   2186, 3),                -- Route Permission
    (31,   2186, 4),                -- Action Permission

    /* System & Logs */
    (2170, 2188, 1),                -- SMS Settings
    (2169, 2188, 2),                -- SMS Log
    (2172, 2188, 3)                 -- Audit Log
) AS v (RouteId, ParentRouteId, SortOrder) ON r.RouteId = v.RouteId;

/* ---------------------------------------------------------------------------
   4. Retire duplicate / unused menu entries (rows are kept, just hidden)
   --------------------------------------------------------------------------- */
UPDATE dbo.Routes
SET IsMenuItem = 0, IsActive = 0
WHERE RouteId IN (
    1,      -- Dashboard at "/" - "/" is now the login page (keep 48 /Dashboard)
    60,     -- duplicate Purchase Drafts (18 stays)
    2180,   -- old "Sales" category: POS and Day-End Closing moved to Sales & Expense
    2181,   -- duplicate Suppliers row (22 stays)
    2187,   -- Appearance (whole menu)
    32,     -- Colors           (child of Appearance)
    40,     -- Colors (Appearance) (child of Appearance)
    69      -- New Item Transfer (menu only; route stays reachable, per decision)
);

/* ---------------------------------------------------------------------------
   5. Grants for the new category nodes
   --------------------------------------------------------------------------- */
INSERT INTO dbo.GroupRoutePermissions (GroupId, RouteId)
SELECT g.GroupId, n.RouteId
FROM (VALUES (4016), (5016), (5017), (5018)) AS g (GroupId)
CROSS JOIN (VALUES
    (2200), (2201), (2202), (2203), (2204), (2205), (2206),
    (2207), (2208), (2209), (2210), (2211), (2212)
) AS n (RouteId)
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.GroupRoutePermissions p
    WHERE p.GroupId = g.GroupId AND p.RouteId = n.RouteId
);

COMMIT TRANSACTION;

/* ---------------------------------------------------------------------------
   6. Review report - the resulting tree
   --------------------------------------------------------------------------- */
SELECT
    r.RouteId,
    r.ParentRouteId,
    r.SortOrder,
    REPLICATE(N'    ', CASE WHEN r2.ParentRouteId IS NULL THEN 0
                            WHEN r3.ParentRouteId IS NULL THEN 1
                            ELSE 2 END)
        + COALESCE(r.MenuTitle, r.RouteName) AS Label,
    r.MenuTitle,
    r.RouteName,
    r.RoutePath,
    r.RouteKey,
    r.IsMenuItem,
    r.IsActive,
    r.Icon,
    (SELECT COUNT(*) FROM dbo.GroupRoutePermissions p WHERE p.RouteId = r.RouteId) AS Grants
FROM dbo.Routes r
LEFT JOIN dbo.Routes r2 ON r2.RouteId = r.ParentRouteId
LEFT JOIN dbo.Routes r3 ON r3.RouteId = r2.ParentRouteId
WHERE r.ParentRouteId IS NULL OR r2.ParentRouteId IS NULL OR r3.ParentRouteId IS NULL
ORDER BY
    ISNULL(ISNULL(r3.SortOrder, r2.SortOrder), r.SortOrder),
    CASE WHEN r.ParentRouteId IS NULL THEN 0 WHEN r2.ParentRouteId IS NULL THEN 1 ELSE 2 END,
    ISNULL(r3.SortOrder, 0),
    ISNULL(r2.SortOrder, 0),
    r.SortOrder,
    r.RouteId;
