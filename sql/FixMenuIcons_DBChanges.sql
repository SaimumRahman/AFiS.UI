-- Fix corrupted sidebar menu icons.
-- Root cause: the Routes.Icon values were stored as mojibake (UTF-8 bytes of
-- private-use glyphs mis-decoded), so Radzen rendered garbage text ("εóè").
-- Fix: store Material Symbols icon NAMES (ASCII ligatures) instead of raw glyphs.
-- Run idempotently; safe to re-run.

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

UPDATE dbo.Routes SET Icon = 'home'                    WHERE RouteId IN (1, 48);
UPDATE dbo.Routes SET Icon = 'dashboard'               WHERE RouteId IN (1152);

-- Company Setup
UPDATE dbo.Routes SET Icon = 'domain'                  WHERE RouteId IN (2173);
UPDATE dbo.Routes SET Icon = 'business'                WHERE RouteId IN (2);
UPDATE dbo.Routes SET Icon = 'storefront'              WHERE RouteId IN (3);
UPDATE dbo.Routes SET Icon = 'apartment'               WHERE RouteId IN (2157);

-- Discount
UPDATE dbo.Routes SET Icon = 'percent'                 WHERE RouteId IN (2174, 107);
UPDATE dbo.Routes SET Icon = 'confirmation_number'     WHERE RouteId IN (108);

-- Human Resources
UPDATE dbo.Routes SET Icon = 'groups'                  WHERE RouteId IN (2175);
UPDATE dbo.Routes SET Icon = 'badge'                   WHERE RouteId IN (4, 5);
UPDATE dbo.Routes SET Icon = 'schedule'                WHERE RouteId IN (6);
UPDATE dbo.Routes SET Icon = 'card_membership'         WHERE RouteId IN (106);
UPDATE dbo.Routes SET Icon = 'checklist'               WHERE RouteId IN (1151);

-- Products & Inventory
UPDATE dbo.Routes SET Icon = 'inventory_2'             WHERE RouteId IN (2176);
UPDATE dbo.Routes SET Icon = 'category'                WHERE RouteId IN (2177, 34);
UPDATE dbo.Routes SET Icon = 'inventory'               WHERE RouteId IN (21, 37);
UPDATE dbo.Routes SET Icon = 'groups'                  WHERE RouteId IN (33);
UPDATE dbo.Routes SET Icon = 'design_services'         WHERE RouteId IN (35);
UPDATE dbo.Routes SET Icon = 'straighten'              WHERE RouteId IN (36, 38);

-- Purchases
UPDATE dbo.Routes SET Icon = 'shopping_cart'           WHERE RouteId IN (2178, 14, 18, 60);
UPDATE dbo.Routes SET Icon = 'qr_code_scanner'         WHERE RouteId IN (20);

-- Transfer
UPDATE dbo.Routes SET Icon = 'local_shipping'          WHERE RouteId IN (2179, 69, 16, 11, 12);
UPDATE dbo.Routes SET Icon = 'description'             WHERE RouteId IN (109);

-- Sales
UPDATE dbo.Routes SET Icon = 'point_of_sale'           WHERE RouteId IN (2180, 116, 1146);

-- Suppliers / Payments
UPDATE dbo.Routes SET Icon = 'storefront'              WHERE RouteId IN (22, 2181);
UPDATE dbo.Routes SET Icon = 'payments'                WHERE RouteId IN (23);
UPDATE dbo.Routes SET Icon = 'account_balance'         WHERE RouteId IN (24);
UPDATE dbo.Routes SET Icon = 'request_quote'           WHERE RouteId IN (25);

-- Accounting Setup
UPDATE dbo.Routes SET Icon = 'account_balance'         WHERE RouteId IN (2182, 1141, 1120, 2153, 1121, 1150);
UPDATE dbo.Routes SET Icon = 'receipt_long'            WHERE RouteId IN (1117, 1140);
UPDATE dbo.Routes SET Icon = 'menu_book'               WHERE RouteId IN (1144);
UPDATE dbo.Routes SET Icon = 'swap_horiz'              WHERE RouteId IN (1147, 1149);
UPDATE dbo.Routes SET Icon = 'payments'                WHERE RouteId IN (1148);

-- CRM
UPDATE dbo.Routes SET Icon = 'people'                  WHERE RouteId IN (2183, 1137);

-- Stock Reports
UPDATE dbo.Routes SET Icon = 'inventory'               WHERE RouteId IN (2184, 7, 17, 2163);
UPDATE dbo.Routes SET Icon = 'assessment'              WHERE RouteId IN (1126, 1127, 2161, 1128, 1129, 1130, 1131, 1132, 1133, 1134, 1135, 1136, 2168, 2167, 2166, 2154, 2171);

-- Accounting Reports
UPDATE dbo.Routes SET Icon = 'assessment'              WHERE RouteId IN (2185, 1122, 1123, 1124, 1125);

-- Security & Access
UPDATE dbo.Routes SET Icon = 'security'                WHERE RouteId IN (2186);
UPDATE dbo.Routes SET Icon = 'admin_panel_settings'    WHERE RouteId IN (28);
UPDATE dbo.Routes SET Icon = 'groups'                  WHERE RouteId IN (29);
UPDATE dbo.Routes SET Icon = 'route'                   WHERE RouteId IN (30);
UPDATE dbo.Routes SET Icon = 'rule'                    WHERE RouteId IN (31);

-- Appearance
UPDATE dbo.Routes SET Icon = 'palette'                 WHERE RouteId IN (2187, 32, 40);

-- Settings
UPDATE dbo.Routes SET Icon = 'settings'                WHERE RouteId IN (2188);
UPDATE dbo.Routes SET Icon = 'sms'                     WHERE RouteId IN (2170, 2169);
UPDATE dbo.Routes SET Icon = 'fact_check'              WHERE RouteId IN (2172);

-- Any remaining NULL/empty icons get a generic fallback
UPDATE dbo.Routes SET Icon = 'link' WHERE (Icon IS NULL OR Icon = '') AND IsMenuItem = 1;
GO
