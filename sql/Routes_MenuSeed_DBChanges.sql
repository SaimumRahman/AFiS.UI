SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
UPDATE dbo.Routes SET
  RouteKey = '/Dashboard',
  Icon = N'home',
  SortOrder = 1,
  IsMenuItem = 1,
  MenuTitle = N'Dashboard',
  MenuDescription = NULL,
  SearchTags = NULL,
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/Dashboard' OR RouteName = N'Dashboard';
UPDATE dbo.Routes SET
  RouteKey = '/AdminDashboard',
  Icon = N'dashboard',
  SortOrder = 2,
  IsMenuItem = 1,
  MenuTitle = N'Admin MD Dashboard',
  MenuDescription = N'Managing Director''s management overview across all branches',
  SearchTags = N'dashboard,admin,md,management,sales,closing',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/AdminDashboard' OR RouteName = N'Admin MD Dashboard';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Company Setup' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Company Setup', NULL, 1, 'CAT:Company Setup:0', NULL, N'domain', 3, 0, N'Company Setup', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/CompanyList',
  Icon = N'business',
  SortOrder = 4,
  IsMenuItem = 1,
  MenuTitle = N'Companies',
  MenuDescription = N'Manage company profiles and basic settings',
  SearchTags = N'company,setup,organization',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CompanyList' OR RouteName = N'Companies';
UPDATE dbo.Routes SET
  RouteKey = '/StoreList',
  Icon = N'storefront',
  SortOrder = 5,
  IsMenuItem = 1,
  MenuTitle = N'Branches',
  MenuDescription = N'Manage branches, stores or locations',
  SearchTags = N'branch,store,location',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/StoreList' OR RouteName = N'Branches / Stores';
UPDATE dbo.Routes SET
  RouteKey = '/CostCenterList',
  Icon = N'apartment',
  SortOrder = 6,
  IsMenuItem = 1,
  MenuTitle = N'Cost Centers',
  MenuDescription = N'Manage accounting cost centers (ACC_Branch)',
  SearchTags = N'cost,center,branch,accounting',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CostCenterList' OR RouteName = N'Cost Centers';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Discount' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Discount', NULL, 1, 'CAT:Discount:0', NULL, N'percent', 7, 0, N'Discount', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/DiscountManagerList',
  Icon = N'percent',
  SortOrder = 8,
  IsMenuItem = 1,
  MenuTitle = N'General Discount',
  MenuDescription = N'Manage general discount configurations',
  SearchTags = N'discount,general,promotion',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/DiscountManagerList' OR RouteName = N'General Discount';
UPDATE dbo.Routes SET
  RouteKey = '/CouponList',
  Icon = N'confirmation_number',
  SortOrder = 9,
  IsMenuItem = 1,
  MenuTitle = N'Coupons',
  MenuDescription = N'Manage discount coupons and promotional codes',
  SearchTags = N'coupon,promotion,discount',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CouponList' OR RouteName = N'Coupon Setup';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Human Resources' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Human Resources', NULL, 1, 'CAT:Human Resources:0', NULL, N'groups', 10, 0, N'Human Resources', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/EmployeeList',
  Icon = N'badge',
  SortOrder = 11,
  IsMenuItem = 1,
  MenuTitle = N'Employees',
  MenuDescription = N'Manage employee records, profiles and assignments',
  SearchTags = N'employee,hr,staff',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/EmployeeList' OR RouteName = N'Employees';
UPDATE dbo.Routes SET
  RouteKey = '/DesignationList',
  Icon = N'badge',
  SortOrder = 12,
  IsMenuItem = 1,
  MenuTitle = N'Designations',
  MenuDescription = N'Define job titles and designations',
  SearchTags = N'designation,job title,role',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/DesignationList' OR RouteName = N'Designations';
UPDATE dbo.Routes SET
  RouteKey = '/ShiftList',
  Icon = N'schedule',
  SortOrder = 13,
  IsMenuItem = 1,
  MenuTitle = N'Work Shifts',
  MenuDescription = N'Manage shift patterns and schedules',
  SearchTags = N'shift,schedule,roster',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ShiftList' OR RouteName = N'Shifts';
UPDATE dbo.Routes SET
  RouteKey = '/CustomerDetailsList',
  Icon = N'people',
  SortOrder = 14,
  IsMenuItem = 1,
  MenuTitle = N'Customer Details',
  MenuDescription = N'Manage Customer Details',
  SearchTags = N'Customer,type,hr',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CustomerDetailsList' OR RouteName = N'Customer Details';
UPDATE dbo.Routes SET
  RouteKey = '/MembershipTypeList',
  Icon = N'card_membership',
  SortOrder = 15,
  IsMenuItem = 1,
  MenuTitle = N'Membership Types',
  MenuDescription = N'Manage membership type configurations',
  SearchTags = N'membership,type,hr',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/MembershipTypeList' OR RouteName = N'Membership Types';
UPDATE dbo.Routes SET
  RouteKey = '/TodoDashboard',
  Icon = N'checklist',
  SortOrder = 16,
  IsMenuItem = 1,
  MenuTitle = N'To-Do List Dashboard',
  MenuDescription = N'Assign, follow up and close work items with branch, role and person-level targeting, activity history and an admin audit view',
  SearchTags = N'todo,task,dashboard,followup,activity',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/TodoDashboard' OR RouteName = N'To Do List';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Products & Inventory' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Products & Inventory', NULL, 1, 'CAT:Products & Inventory:0', NULL, N'inventory_2', 17, 0, N'Products & Inventory', NULL, NULL, 0, 0, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Item Attributes' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Item Attributes', NULL, 1, 'CAT:Item Attributes:1', NULL, N'category', 18, 0, N'Item Attributes', N'Manage product attributes like colors, groups and designs', N'attribute,product,inventory', 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/ColorsList',
  Icon = N'palette',
  SortOrder = 19,
  IsMenuItem = 1,
  MenuTitle = N'Colors',
  MenuDescription = N'Manage product colors',
  SearchTags = N'color,attribute',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ColorsList' OR RouteName = N'Colors';
UPDATE dbo.Routes SET
  RouteKey = '/GroupsList',
  Icon = N'groups',
  SortOrder = 20,
  IsMenuItem = 1,
  MenuTitle = N'Groups',
  MenuDescription = N'Manage product groups',
  SearchTags = N'group,attribute',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/GroupsList' OR RouteName = N'Groups';
UPDATE dbo.Routes SET
  RouteKey = '/SubGroupsList',
  Icon = N'category',
  SortOrder = 21,
  IsMenuItem = 1,
  MenuTitle = N'SubGroups',
  MenuDescription = N'Manage product sub-groups',
  SearchTags = N'subgroup,attribute',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SubGroupsList' OR RouteName = N'Products';
UPDATE dbo.Routes SET
  RouteKey = '/DesignsList',
  Icon = N'design_services',
  SortOrder = 22,
  IsMenuItem = 1,
  MenuTitle = N'Designs',
  MenuDescription = N'Manage product designs per sub-product',
  SearchTags = N'design,attribute,style',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/DesignsList' OR RouteName = N'Sub Products';
UPDATE dbo.Routes SET
  RouteKey = '/MesurementUnitsList',
  Icon = N'straighten',
  SortOrder = 23,
  IsMenuItem = 1,
  MenuTitle = N'Measurement Units',
  MenuDescription = N'Manage measurement units',
  SearchTags = N'unit,measure,attribute',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/MesurementUnitsList' OR RouteName = N'Measurement Units';
UPDATE dbo.Routes SET
  RouteKey = '/ItemsList',
  Icon = N'inventory',
  SortOrder = 24,
  IsMenuItem = 1,
  MenuTitle = N'Items',
  MenuDescription = N'Manage inventory items',
  SearchTags = N'item,inventory,product',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ItemsList' OR RouteName = N'Items';
UPDATE dbo.Routes SET
  RouteKey = '/SizesList',
  Icon = N'straighten',
  SortOrder = 25,
  IsMenuItem = 1,
  MenuTitle = N'Sizes',
  MenuDescription = N'Manage product size variants',
  SearchTags = N'size,variant,inventory',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SizesList' OR RouteName = N'Sizes';
UPDATE dbo.Routes SET
  RouteKey = '/StockOpeningList',
  Icon = N'inventory',
  SortOrder = 26,
  IsMenuItem = 1,
  MenuTitle = N'Stock Opening',
  MenuDescription = N'Create and review opening stock batches',
  SearchTags = N'stock,opening,inventory',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/StockOpeningList' OR RouteName = N'Stock Opening';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Purchases' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Purchases', NULL, 1, 'CAT:Purchases:0', NULL, N'shopping_cart', 27, 0, N'Purchases', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/PurchaseList',
  Icon = N'shopping_cart',
  SortOrder = 28,
  IsMenuItem = 1,
  MenuTitle = N'Purchase Entry',
  MenuDescription = N'Create and track purchase entries',
  SearchTags = N'purchase,entry',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/PurchaseList' OR RouteName = N'Purchase';
UPDATE dbo.Routes SET
  RouteKey = '/PurchaseDraftList',
  Icon = N'shopping_cart',
  SortOrder = 29,
  IsMenuItem = 1,
  MenuTitle = N'Purchase Drafts',
  MenuDescription = N'Manage draft purchase entries before posting',
  SearchTags = N'draft,purchase',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/PurchaseDraftList' OR RouteName = N'Purchase Drafts';
UPDATE dbo.Routes SET
  RouteKey = '/BarcodePrint',
  Icon = N'qr_code_scanner',
  SortOrder = 30,
  IsMenuItem = 1,
  MenuTitle = N'Barcode Print',
  MenuDescription = N'Print barcodes for inventory items',
  SearchTags = N'barcode,print,inventory',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/BarcodePrint' OR RouteName = N'Barcode Print';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Transfer' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Transfer', NULL, 1, 'CAT:Transfer:0', NULL, N'local_shipping', 31, 0, N'Transfer', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/ItemTransferEntry',
  Icon = N'local_shipping',
  SortOrder = 32,
  IsMenuItem = 1,
  MenuTitle = N'New Item Transfer',
  MenuDescription = N'Create a new item transfer between stores',
  SearchTags = N'transfer,new,item,dispatch',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ItemTransferEntry' OR RouteName = N'New Transfer';
UPDATE dbo.Routes SET
  RouteKey = '/ItemsTransferList',
  Icon = N'local_shipping',
  SortOrder = 33,
  IsMenuItem = 1,
  MenuTitle = N'Items Transfer List',
  MenuDescription = N'View all item transfers',
  SearchTags = N'items,transfer,inventory',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ItemsTransferList' OR RouteName = N'Transfer List';
UPDATE dbo.Routes SET
  RouteKey = '/UndispatchedTransferList',
  Icon = N'local_shipping',
  SortOrder = 34,
  IsMenuItem = 1,
  MenuTitle = N'Undispatched Transfer List',
  MenuDescription = N'Manage transfers pending dispatch',
  SearchTags = N'transfer,undispatched,inventory',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/UndispatchedTransferList' OR RouteName = N'Dispatch';
UPDATE dbo.Routes SET
  RouteKey = '/DispatchedTransferList',
  Icon = N'local_shipping',
  SortOrder = 35,
  IsMenuItem = 1,
  MenuTitle = N'Dispatched Transfer List',
  MenuDescription = N'Manage completed dispatched transfers',
  SearchTags = N'transfer,dispatched,inventory',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/DispatchedTransferList' OR RouteName = N'TR Receive';
UPDATE dbo.Routes SET
  RouteKey = '/InvRequisitionList',
  Icon = N'description',
  SortOrder = 36,
  IsMenuItem = 1,
  MenuTitle = N'Requisition',
  MenuDescription = N'Manage inventory requisitions',
  SearchTags = N'requisition,order,purchase',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/InvRequisitionList' OR RouteName = N'Requisition';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Sales' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Sales', NULL, 1, 'CAT:Sales:0', NULL, N'point_of_sale', 37, 0, N'Sales', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/SalesPOS',
  Icon = N'point_of_sale',
  SortOrder = 38,
  IsMenuItem = 1,
  MenuTitle = N'POS',
  MenuDescription = N'Manage vendor and supplier records',
  SearchTags = N'supplier,vendor',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SalesPOS' OR RouteName = N'POS';
UPDATE dbo.Routes SET
  RouteKey = '/CounterClosing',
  Icon = N'point_of_sale',
  SortOrder = 39,
  IsMenuItem = 1,
  MenuTitle = N'POS',
  MenuDescription = N'Manage vendor and supplier records',
  SearchTags = N'supplier,vendor',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CounterClosing' OR RouteName = N'Counter Closing';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Suppliers' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Suppliers', NULL, 1, 'CAT:Suppliers:0', NULL, N'storefront', 40, 0, N'Suppliers', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/SuppliersList',
  Icon = N'storefront',
  SortOrder = 41,
  IsMenuItem = 1,
  MenuTitle = N'Suppliers',
  MenuDescription = N'Manage vendor and supplier records',
  SearchTags = N'supplier,vendor',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SuppliersList' OR RouteName = N'Suppliers';
UPDATE dbo.Routes SET
  RouteKey = '/SupplierPaymentsList',
  Icon = N'payments',
  SortOrder = 42,
  IsMenuItem = 1,
  MenuTitle = N'Supplier Payments',
  MenuDescription = N'Record and track payments to suppliers',
  SearchTags = N'payment,supplier,finance',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SupplierPaymentsList' OR RouteName = N'Supplier Payments';
UPDATE dbo.Routes SET
  RouteKey = '/SupplierLedger',
  Icon = N'account_balance',
  SortOrder = 43,
  IsMenuItem = 1,
  MenuTitle = N'Supplier Ledger',
  MenuDescription = N'View supplier account statements',
  SearchTags = N'ledger,supplier,statement',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SupplierLedger' OR RouteName = N'Supplier Ledger';
UPDATE dbo.Routes SET
  RouteKey = '/SupplierOutstanding',
  Icon = N'request_quote',
  SortOrder = 44,
  IsMenuItem = 1,
  MenuTitle = N'Supplier Outstanding',
  MenuDescription = N'View outstanding balances per supplier',
  SearchTags = N'outstanding,balance,supplier',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SupplierOutstanding' OR RouteName = N'Outstanding';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Accounting Setup' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Accounting Setup', NULL, 1, 'CAT:Accounting Setup:0', NULL, N'account_balance', 45, 0, N'Accounting Setup', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/FinancialAccountsList',
  Icon = N'account_balance',
  SortOrder = 46,
  IsMenuItem = 1,
  MenuTitle = N'Account Groups',
  MenuDescription = N'Organize accounts into categories and groups',
  SearchTags = N'account,group,finance,coa',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/FinancialAccountsList' OR RouteName = N'Financial Accounts';
UPDATE dbo.Routes SET
  RouteKey = '/ChartOfAccountsList',
  Icon = N'account_balance',
  SortOrder = 47,
  IsMenuItem = 1,
  MenuTitle = N'Chart of Accounts',
  MenuDescription = N'Manage the general ledger chart of accounts (groups and posting accounts) with nature and party types',
  SearchTags = N'account,chart,ledger,coa,accounting',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ChartOfAccountsList' OR RouteName = N'Chart of Accounts';
UPDATE dbo.Routes SET
  RouteKey = '/BanksList',
  Icon = N'account_balance',
  SortOrder = 48,
  IsMenuItem = 1,
  MenuTitle = N'Account Groups',
  MenuDescription = N'Organize accounts into categories and groups',
  SearchTags = N'account,group,finance,coa',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/BanksList' OR RouteName = N'Banks';
UPDATE dbo.Routes SET
  RouteKey = '/DailyExpenses',
  Icon = N'receipt_long',
  SortOrder = 49,
  IsMenuItem = 1,
  MenuTitle = N'Daily Expenses',
  MenuDescription = N'Record and track daily business expenses',
  SearchTags = N'expense,daily,billing,finance',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/DailyExpenses' OR RouteName = N'Daily Expense Entry';
UPDATE dbo.Routes SET
  RouteKey = '/PostLedger',
  Icon = N'receipt_long',
  SortOrder = 50,
  IsMenuItem = 1,
  MenuTitle = N'Post Ledger',
  MenuDescription = N'Review and post the day''s daily expenses to the general ledger',
  SearchTags = N'ledger,post,expense,finance,gl,voucher',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/PostLedger' OR RouteName = N'Post Ledger';
UPDATE dbo.Routes SET
  RouteKey = '/OpeningBalance',
  Icon = N'account_balance',
  SortOrder = 51,
  IsMenuItem = 1,
  MenuTitle = N'Opening Balance',
  MenuDescription = N'Post one balanced opening-balance voucher per branch and fiscal year',
  SearchTags = N'opening,balance,ledger,finance,accounting,voucher',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/OpeningBalance' OR RouteName = N'Opening Balance';
UPDATE dbo.Routes SET
  RouteKey = '/ManualJournalList',
  Icon = N'menu_book',
  SortOrder = 52,
  IsMenuItem = 1,
  MenuTitle = N'Manual Journal',
  MenuDescription = N'Enter, post and reverse balanced double-entry journals (JRN) by hand',
  SearchTags = N'journal,voucher,ledger,finance,accounting,manual,jrn',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ManualJournalList' OR RouteName = N'Manual Journal';
UPDATE dbo.Routes SET
  RouteKey = '/ContraEntry',
  Icon = N'swap_horiz',
  SortOrder = 53,
  IsMenuItem = 1,
  MenuTitle = N'Contra Entry',
  MenuDescription = N'Transfer Cash to Bank, Bank to Cash, or Bank to Bank between ledgers',
  SearchTags = N'contra,cash,bank,transfer,accounting',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ContraEntry' OR RouteName = N'Contra Entry';
UPDATE dbo.Routes SET
  RouteKey = '/PosSettlement',
  Icon = N'payments',
  SortOrder = 54,
  IsMenuItem = 1,
  MenuTitle = N'POS / MFS Settlement',
  MenuDescription = N'Settle POS and MFS transactions to bank with commission split',
  SearchTags = N'pos,mfs,settlement,bank,commission',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/PosSettlement' OR RouteName = N'POS / MFS Settlement';
UPDATE dbo.Routes SET
  RouteKey = '/CashSwap',
  Icon = N'swap_horiz',
  SortOrder = 55,
  IsMenuItem = 1,
  MenuTitle = N'Cash Swap',
  MenuDescription = N'Send cash between branches in transit until receiver accepts',
  SearchTags = N'cash,swap,branch,transfer',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CashSwap' OR RouteName = N'Cash Swap';
UPDATE dbo.Routes SET
  RouteKey = '/BranchLoan',
  Icon = N'account_balance',
  SortOrder = 56,
  IsMenuItem = 1,
  MenuTitle = N'Branch Loan',
  MenuDescription = N'Issue temporary inter-branch loans with accept and repay',
  SearchTags = N'loan,branch,inter-branch',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/BranchLoan' OR RouteName = N'Branch Loan';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'CRM' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'CRM', NULL, 1, 'CAT:CRM:0', NULL, N'people', 57, 0, N'CRM', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/CustomerDetailsList',
  Icon = N'people',
  SortOrder = 58,
  IsMenuItem = 1,
  MenuTitle = N'Account Groups',
  MenuDescription = N'Organize accounts into categories and groups',
  SearchTags = N'account,group,finance,coa',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CustomerDetailsList' OR RouteName = N'Registration';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Stock Reports' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Stock Reports', NULL, 1, 'CAT:Stock Reports:0', NULL, N'inventory', 59, 0, N'Stock Reports', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/CurrentStockReport',
  Icon = N'inventory',
  SortOrder = 60,
  IsMenuItem = 1,
  MenuTitle = N'Current Stock Report',
  MenuDescription = N'Current stock quantity and value by branch, group and product type',
  SearchTags = N'stock,current,inventory,report',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CurrentStockReport' OR RouteName = N'Current Stock';
UPDATE dbo.Routes SET
  RouteKey = '/StockLedger',
  Icon = N'inventory',
  SortOrder = 61,
  IsMenuItem = 1,
  MenuTitle = N'Stock Ledger',
  MenuDescription = N'View opening stock, receipts, issues and closing stock by store',
  SearchTags = N'stock,ledger,inventory,opening,closing,receive,issue',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/StockLedger' OR RouteName = N'Stock Ledger';
UPDATE dbo.Routes SET
  RouteKey = '/ItemStatement',
  Icon = N'inventory',
  SortOrder = 62,
  IsMenuItem = 1,
  MenuTitle = N'Item Statement',
  MenuDescription = N'Comprehensive item statement: per-size branch matrix of purchases, sales, transfers, returns and adjustments with opening/closing balances',
  SearchTags = N'item,statement,stock,branch,matrix,transaction',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ItemStatement' OR RouteName = N'Item Statement';
UPDATE dbo.Routes SET
  RouteKey = '/ProfitLossReport',
  Icon = N'assessment',
  SortOrder = 63,
  IsMenuItem = 1,
  MenuTitle = N'Profit / Loss Report',
  MenuDescription = N'Per-item profit & loss: total in, total out, average purchase price and total sale',
  SearchTags = N'profit,loss,report,item',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ProfitLossReport' OR RouteName = N'Profit / Loss';
UPDATE dbo.Routes SET
  RouteKey = '/BookingReport',
  Icon = N'assessment',
  SortOrder = 64,
  IsMenuItem = 1,
  MenuTitle = N'Booking Report',
  MenuDescription = N'Currently booked (not yet delivered) invoices with rate, quantity, gross, discount, paid and due',
  SearchTags = N'booking,report,invoice,due',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/BookingReport' OR RouteName = N'Booking Report';
UPDATE dbo.Routes SET
  RouteKey = '/CustomerSalesReport',
  Icon = N'assessment',
  SortOrder = 65,
  IsMenuItem = 1,
  MenuTitle = N'Customer-wise Sales Report',
  MenuDescription = N'Customer purchase overview with drill-down: lifetime spend, invoice history, itemized lines, receipt preview and print/PDF',
  SearchTags = N'sales,report,customer,summary,receipt,drill-down',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CustomerSalesReport' OR RouteName = N'Customer-wise Sales Report';
UPDATE dbo.Routes SET
  RouteKey = '/CustomerWiseSalesDetailReport',
  Icon = N'assessment',
  SortOrder = 66,
  IsMenuItem = 1,
  MenuTitle = N'Customer-wise Sales - Detail Report',
  MenuDescription = N'Item level sales grouped by customer and invoice, with per-customer subtotals and a grand total',
  SearchTags = N'sales,report,customer,detail,invoice',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CustomerWiseSalesDetailReport' OR RouteName = N'Customer-wise Sales Detail';
UPDATE dbo.Routes SET
  RouteKey = '/ExchangeReport',
  Icon = N'assessment',
  SortOrder = 67,
  IsMenuItem = 1,
  MenuTitle = N'Exchange Report',
  MenuDescription = N'Item exchanges showing old and new invoice, returned and replacement items, adjustment and amount paid',
  SearchTags = N'exchange,report,return,adjustment,sales',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ExchangeReport' OR RouteName = N'Exchange Report';
UPDATE dbo.Routes SET
  RouteKey = '/GroupWiseSalesSummaryReport',
  Icon = N'assessment',
  SortOrder = 68,
  IsMenuItem = 1,
  MenuTitle = N'Group-wise Sales Summary Report',
  MenuDescription = N'Net sales (after discount) per product group split across the HLS, GEC and BTB branches, with a computed grand total',
  SearchTags = N'sales,report,group,summary,branch,discount',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/GroupWiseSalesSummaryReport' OR RouteName = N'Group-wise Sales Summary';
UPDATE dbo.Routes SET
  RouteKey = '/GroupWiseSalesDetailsReport',
  Icon = N'assessment',
  SortOrder = 69,
  IsMenuItem = 1,
  MenuTitle = N'Group-wise Sales - Details Report',
  MenuDescription = N'SubProduct level net sales (after discount) per product group split across the HLS, GEC and BTB branches, with per-block subtotals and a computed grand total',
  SearchTags = N'sales,report,group,details,subproduct,branch',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/GroupWiseSalesDetailsReport' OR RouteName = N'Group-wise Sales Details';
UPDATE dbo.Routes SET
  RouteKey = '/InvoiceWiseSaleSummaryReport',
  Icon = N'assessment',
  SortOrder = 70,
  IsMenuItem = 1,
  MenuTitle = N'Invoice-wise Sale Summary Report',
  MenuDescription = N'Per-invoice gross, discount, vat, net, cash, card and due amounts grouped by the user who made the sale, with per-user subtotals and a grand total',
  SearchTags = N'sales,report,invoice,summary,cash,due',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/InvoiceWiseSaleSummaryReport' OR RouteName = N'Invoice-wise Sale Summary';
UPDATE dbo.Routes SET
  RouteKey = '/PayTypeWiseSalesDetailsReport',
  Icon = N'assessment',
  SortOrder = 71,
  IsMenuItem = 1,
  MenuTitle = N'Pay Type-wise Sales - Details Report',
  MenuDescription = N'Per-invoice net, exchange and payment split across cash, CityPOS, DBBLPOS, Bkash and Nagad with dues, grouped by date with a DaySum per day and a grand total',
  SearchTags = N'sales,report,payment,details,cash,bkash,nagad',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/PayTypeWiseSalesDetailsReport' OR RouteName = N'Pay Type-wise Sales Details';
UPDATE dbo.Routes SET
  RouteKey = '/PurchaseDetailReport',
  Icon = N'assessment',
  SortOrder = 72,
  IsMenuItem = 1,
  MenuTitle = N'Purchase Detail Report',
  MenuDescription = N'Purchase challan with per-item cost breakdown (product, carrying, transport, operation, VAT), quantity, purchase total and sale total grouped by bill and product group',
  SearchTags = N'purchase,report,challan,cost,supplier,detail',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/PurchaseDetailReport' OR RouteName = N'Purchase Detail';
UPDATE dbo.Routes SET
  RouteKey = '/SalesmanWiseDetailedReport',
  Icon = N'assessment',
  SortOrder = 73,
  IsMenuItem = 1,
  MenuTitle = N'Salesman-wise Detailed Report',
  MenuDescription = N'Item-level sales grouped by salesman with gross, campaign and invoice discounts, exchange, net paid and dues per invoice, with per-salesman subtotals and a grand total',
  SearchTags = N'sales,report,salesman,detail,invoice,exchange,due',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SalesmanWiseDetailedReport' OR RouteName = N'Salesman-wise Detailed';
UPDATE dbo.Routes SET
  RouteKey = '/SalesmanWiseSummaryReport',
  Icon = N'assessment',
  SortOrder = 74,
  IsMenuItem = 1,
  MenuTitle = N'Salesman-wise Summary Report',
  MenuDescription = N'Sales grouped by salesman and date with product-group totals, discount percentage and amount, exchange and net paid, with per-day DaySum and per-salesman subtotals',
  SearchTags = N'sales,report,salesman,summary,product,discount',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SalesmanWiseSummaryReport' OR RouteName = N'Salesman-wise Summary';
UPDATE dbo.Routes SET
  RouteKey = '/SalesComparisonReport',
  Icon = N'assessment',
  SortOrder = 75,
  IsMenuItem = 1,
  MenuTitle = N'Branch Sales Comparison Report',
  MenuDescription = N'Per-period (day/month) gross, discount and net sales for each selected branch with a combined total column and a YTD row',
  SearchTags = N'sales,report,branch,comparison,discount,ytd',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SalesComparisonReport' OR RouteName = N'Branch Sales Comparison';
UPDATE dbo.Routes SET
  RouteKey = '/SalesBookingReport',
  Icon = N'assessment',
  SortOrder = 76,
  IsMenuItem = 1,
  MenuTitle = N'Sales & Booking Report',
  MenuDescription = N'Branch-wise sales, exchanges and new bookings with item/salesman lines, payment breakdown, dues and a collection summary',
  SearchTags = N'sales,booking,report,branch,collection,exchange',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SalesBookingReport' OR RouteName = N'Sales & Booking Report';
UPDATE dbo.Routes SET
  RouteKey = '/SaleAnalysisReport',
  Icon = N'assessment',
  SortOrder = 77,
  IsMenuItem = 1,
  MenuTitle = N'Sale Analysis Report (Fast / Slow Selling)',
  MenuDescription = N'Fast and slow selling items by branch with item, group, origin, catalogue and color filters, period thresholds, KPIs and a branch pivot, PDF export',
  SearchTags = N'sale,analysis,fast,slow,selling,report,branch,pivot',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SaleAnalysisReport' OR RouteName = N'Sale Analysis Report';
UPDATE dbo.Routes SET
  RouteKey = '/CollectionSummaryReport',
  Icon = N'assessment',
  SortOrder = 78,
  IsMenuItem = 1,
  MenuTitle = N'Collection Summary',
  MenuDescription = N'Invoice-wise collection & payment mode report with channel-wise totals',
  SearchTags = N'collection,payment,report,branch,invoice',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/CollectionSummaryReport' OR RouteName = N'Collection Summary';
UPDATE dbo.Routes SET
  RouteKey = '/StockAgingReport',
  Icon = N'assessment',
  SortOrder = 79,
  IsMenuItem = 1,
  MenuTitle = N'Stock Aging Report',
  MenuDescription = N'Stock aging matrix with transfer/dead-stock/broken-size-run actions',
  SearchTags = N'stock,aging,transfer,report,branch',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/StockAgingReport' OR RouteName = N'Stock Aging';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Accounting Reports' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Accounting Reports', NULL, 1, 'CAT:Accounting Reports:0', NULL, N'assessment', 80, 0, N'Accounting Reports', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/AccountingTrialBalance',
  Icon = N'assessment',
  SortOrder = 81,
  IsMenuItem = 1,
  MenuTitle = N'Trial Balance',
  MenuDescription = N'Trial balance for a date range with branch filter: opening, period debit, period credit and closing',
  SearchTags = N'trial,balance,accounting,report',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/AccountingTrialBalance' OR RouteName = N'Trial Balance';
UPDATE dbo.Routes SET
  RouteKey = '/AccountingGeneralLedger',
  Icon = N'assessment',
  SortOrder = 82,
  IsMenuItem = 1,
  MenuTitle = N'General Ledger',
  MenuDescription = N'Posted general ledger entries by date range and branch: voucher, account, party, debit, credit and net',
  SearchTags = N'ledger,general,accounting,report',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/AccountingGeneralLedger' OR RouteName = N'General Ledger';
UPDATE dbo.Routes SET
  RouteKey = '/AccountingPartyBalance',
  Icon = N'assessment',
  SortOrder = 83,
  IsMenuItem = 1,
  MenuTitle = N'Party Balance',
  MenuDescription = N'Outstanding balances per party and account: receivables, payables and advances',
  SearchTags = N'party,balance,outstanding,accounting,report',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/AccountingPartyBalance' OR RouteName = N'Party Balance';
UPDATE dbo.Routes SET
  RouteKey = '/AccountingBalanceRollup',
  Icon = N'assessment',
  SortOrder = 84,
  IsMenuItem = 1,
  MenuTitle = N'Balance Rollup (Group Summary)',
  MenuDescription = N'Group-level totals per period (Tally Group Summary style)',
  SearchTags = N'rollup,group,summary,accounting,report',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/AccountingBalanceRollup' OR RouteName = N'Balance Rollup';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Security & Access' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Security & Access', NULL, 1, 'CAT:Security & Access:0', NULL, N'security', 85, 0, N'Security & Access', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/GroupRoleList',
  Icon = N'admin_panel_settings',
  SortOrder = 86,
  IsMenuItem = 1,
  MenuTitle = N'Group Roles',
  MenuDescription = N'Define roles and permissions',
  SearchTags = N'role,permission,security',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/GroupRoleList' OR RouteName = N'Group Roles';
UPDATE dbo.Routes SET
  RouteKey = '/UserGroupList',
  Icon = N'groups',
  SortOrder = 87,
  IsMenuItem = 1,
  MenuTitle = N'User Group Assignment',
  MenuDescription = N'Assign users to security groups',
  SearchTags = N'user,group,assignment,access',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/UserGroupList' OR RouteName = N'User Groups';
UPDATE dbo.Routes SET
  RouteKey = '/GroupRoutePermissionAdd',
  Icon = N'route',
  SortOrder = 88,
  IsMenuItem = 1,
  MenuTitle = N'Route Permissions',
  MenuDescription = N'Control menu and page access per group',
  SearchTags = N'route,permission,group,access',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/GroupRoutePermissionAdd' OR RouteName = N'Route Permissions';
UPDATE dbo.Routes SET
  RouteKey = '/GroupActionPermissionsAdd',
  Icon = N'rule',
  SortOrder = 89,
  IsMenuItem = 1,
  MenuTitle = N'Action Permissions',
  MenuDescription = N'Control feature-level actions per group',
  SearchTags = N'action,permission,group,security',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/GroupActionPermissionsAdd' OR RouteName = N'Action Permissions';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Appearance' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Appearance', NULL, 1, 'CAT:Appearance:0', NULL, N'palette', 90, 0, N'Appearance', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/ColorsList',
  Icon = N'palette',
  SortOrder = 91,
  IsMenuItem = 1,
  MenuTitle = N'Color Settings',
  MenuDescription = N'Customize application color theme',
  SearchTags = N'theme,color,appearance',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/ColorsList' OR RouteName = N'Colors';
IF NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE RouteName = N'Settings' AND RoutePath IS NULL)
INSERT INTO dbo.Routes (RouteName, RoutePath, IsActive, RouteKey, ParentRouteId, Icon, SortOrder, IsMenuItem, MenuTitle, MenuDescription, SearchTags, IsNew, IsUpdated, IsPro)
VALUES (N'Settings', NULL, 1, 'CAT:Settings:0', NULL, N'settings', 92, 0, N'Settings', NULL, NULL, 0, 0, 0);
UPDATE dbo.Routes SET
  RouteKey = '/SmsSettings',
  Icon = N'sms',
  SortOrder = 93,
  IsMenuItem = 1,
  MenuTitle = N'SMS Settings',
  MenuDescription = N'Configure SMS provider and message templates',
  SearchTags = N'sms,settings,template,notification',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SmsSettings' OR RouteName = N'SMS Settings';
UPDATE dbo.Routes SET
  RouteKey = '/SmsLog',
  Icon = N'sms',
  SortOrder = 94,
  IsMenuItem = 1,
  MenuTitle = N'SMS Log',
  MenuDescription = N'View sent SMS delivery log',
  SearchTags = N'sms,log,delivery,history',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/SmsLog' OR RouteName = N'SMS Log';
UPDATE dbo.Routes SET
  RouteKey = '/AuditLog',
  Icon = N'fact_check',
  SortOrder = 95,
  IsMenuItem = 1,
  MenuTitle = N'Audit Log',
  MenuDescription = N'View before/after history of critical records',
  SearchTags = N'audit,history,log,changes',
  IsNew = 0,
  IsUpdated = 0,
  IsPro = 0
WHERE RoutePath = N'/AuditLog' OR RouteName = N'Audit Log';

UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Company Setup:0')
WHERE RouteKey = '/CompanyList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Company Setup:0')
WHERE RouteKey = '/StoreList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Company Setup:0')
WHERE RouteKey = '/CostCenterList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Discount:0')
WHERE RouteKey = '/DiscountManagerList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Discount:0')
WHERE RouteKey = '/CouponList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Human Resources:0')
WHERE RouteKey = '/EmployeeList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Human Resources:0')
WHERE RouteKey = '/DesignationList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Human Resources:0')
WHERE RouteKey = '/ShiftList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Human Resources:0')
WHERE RouteKey = '/CustomerDetailsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Human Resources:0')
WHERE RouteKey = '/MembershipTypeList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Human Resources:0')
WHERE RouteKey = '/TodoDashboard';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Products & Inventory:0')
WHERE RouteKey = 'CAT:Item Attributes:1';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Item Attributes:1')
WHERE RouteKey = '/ColorsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Item Attributes:1')
WHERE RouteKey = '/GroupsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Item Attributes:1')
WHERE RouteKey = '/SubGroupsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Item Attributes:1')
WHERE RouteKey = '/DesignsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Item Attributes:1')
WHERE RouteKey = '/MesurementUnitsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Item Attributes:1')
WHERE RouteKey = '/ItemsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Item Attributes:1')
WHERE RouteKey = '/SizesList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Products & Inventory:0')
WHERE RouteKey = '/StockOpeningList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Purchases:0')
WHERE RouteKey = '/PurchaseList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Purchases:0')
WHERE RouteKey = '/PurchaseDraftList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Purchases:0')
WHERE RouteKey = '/BarcodePrint';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Transfer:0')
WHERE RouteKey = '/ItemTransferEntry';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Transfer:0')
WHERE RouteKey = '/ItemsTransferList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Transfer:0')
WHERE RouteKey = '/UndispatchedTransferList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Transfer:0')
WHERE RouteKey = '/DispatchedTransferList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Transfer:0')
WHERE RouteKey = '/InvRequisitionList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Sales:0')
WHERE RouteKey = '/SalesPOS';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Sales:0')
WHERE RouteKey = '/CounterClosing';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Suppliers:0')
WHERE RouteKey = '/SuppliersList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Suppliers:0')
WHERE RouteKey = '/SupplierPaymentsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Suppliers:0')
WHERE RouteKey = '/SupplierLedger';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Suppliers:0')
WHERE RouteKey = '/SupplierOutstanding';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/FinancialAccountsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/ChartOfAccountsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/BanksList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/DailyExpenses';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/PostLedger';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/OpeningBalance';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/ManualJournalList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/ContraEntry';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/PosSettlement';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/CashSwap';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Setup:0')
WHERE RouteKey = '/BranchLoan';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:CRM:0')
WHERE RouteKey = '/CustomerDetailsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/CurrentStockReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/StockLedger';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/ItemStatement';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/ProfitLossReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/BookingReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/CustomerSalesReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/CustomerWiseSalesDetailReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/ExchangeReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/GroupWiseSalesSummaryReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/GroupWiseSalesDetailsReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/InvoiceWiseSaleSummaryReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/PayTypeWiseSalesDetailsReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/PurchaseDetailReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/SalesmanWiseDetailedReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/SalesmanWiseSummaryReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/SalesComparisonReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/SalesBookingReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/SaleAnalysisReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/CollectionSummaryReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Stock Reports:0')
WHERE RouteKey = '/StockAgingReport';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Reports:0')
WHERE RouteKey = '/AccountingTrialBalance';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Reports:0')
WHERE RouteKey = '/AccountingGeneralLedger';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Reports:0')
WHERE RouteKey = '/AccountingPartyBalance';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Accounting Reports:0')
WHERE RouteKey = '/AccountingBalanceRollup';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Security & Access:0')
WHERE RouteKey = '/GroupRoleList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Security & Access:0')
WHERE RouteKey = '/UserGroupList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Security & Access:0')
WHERE RouteKey = '/GroupRoutePermissionAdd';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Security & Access:0')
WHERE RouteKey = '/GroupActionPermissionsAdd';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Appearance:0')
WHERE RouteKey = '/ColorsList';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Settings:0')
WHERE RouteKey = '/SmsSettings';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Settings:0')
WHERE RouteKey = '/SmsLog';
UPDATE dbo.Routes SET ParentRouteId = (SELECT RouteId FROM dbo.Routes WHERE RouteKey = 'CAT:Settings:0')
WHERE RouteKey = '/AuditLog';

