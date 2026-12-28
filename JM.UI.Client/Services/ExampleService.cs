using JM.UI.Entities.Models;
namespace JM.UI.Client.Services
{
    public class ExampleService
    {
        private readonly Example[] allExamples = new[]
                {
            // ─────────────────────────────────────────
            // 1. Dashboard
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Dashboard",
                Path = "/Dashboard",
                Icon = "\ue88a"
            },
            new Example
            {
                Name        = "Admin MD Dashboard",
                Path        = "/AdminDashboard",
                Icon        = "\ue88a",
                Title       = "Admin MD Dashboard",
                Description = "Managing Director's management overview across all branches",
                Tags        = new[] { "dashboard", "admin", "md", "management", "sales", "closing" }
            },

           
            // ─────────────────────────────────────────
            // 2. Company Setup
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Company Setup",
                Icon = "\ue7f1",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "Companies",
                        Path        = "/CompanyList",
                        Icon        = "\ue7f1",
                        Title       = "Companies",
                        Description = "Manage company profiles and basic settings",
                        Tags        = new[] { "company", "setup", "organization" }
                    },
                    new Example
                    {
                        Name        = "Branches / Stores",
                        Path        = "/StoreList",
                        Icon        = "\ue8f4",
                        Title       = "Branches",
                        Description = "Manage branches, stores or locations",
                        Tags        = new[] { "branch", "store", "location" }
                    },
                    new Example
                    {
                        Name        = "Cost Centers",
                        Path        = "/CostCenterList",
                        Icon        = "\uea3b",
                        Title       = "Cost Centers",
                        Description = "Manage accounting cost centers (ACC_Branch)",
                        Tags        = new[] { "cost", "center", "branch", "accounting" }
                    }
                }
            },
            // ─────────────────────────────────────────
            // 2. Discount Setup
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Discounts & Promotions",
                Icon = "\ue8d2",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "General Discount",
                        Path        = "/DiscountManagerList",
                        Icon        = "\ue8d2",
                        Title       = "General Discount",
                        Description = "Manage general discount configurations",
                        Tags        = new[] { "discount", "general", "promotion" }
                    },
                    new Example
                    {
                        Name        = "Coupon Setup",
                        Path        = "/CouponList",
                        Icon        = "\ue8d2",
                        Title       = "Coupons",
                        Description = "Manage discount coupons and promotional codes",
                        Tags        = new[] { "coupon", "promotion", "discount" }
                    }
                }
            },
 
            // ─────────────────────────────────────────
            // 3. Human Resources
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Human Resources",
                Icon = "\ue7fd",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "Employees",
                        Path        = "/EmployeeList",
                        Icon        = "\ue7fd",
                        Title       = "Employees",
                        Description = "Manage employee records, profiles and assignments",
                        Tags        = new[] { "employee", "hr", "staff" }
                    },
                    new Example
                    {
                        Name        = "Designations",
                        Path        = "/DesignationList",
                        Icon        = "\ue749",
                        Title       = "Designations",
                        Description = "Define job titles and designations",
                        Tags        = new[] { "designation", "job title", "role" }
                    },
                    new Example
                    {
                        Name        = "Shifts",
                        Path        = "/ShiftList",
                        Icon        = "\ue8d6",
                        Title       = "Work Shifts",
                        Description = "Manage shift patterns and schedules",
                        Tags        = new[] { "shift", "schedule", "roster" }
                    },
                    new Example
                    {
                        Name        = "Customer Details",
                        Path        = "/CustomerDetailsList",
                        Icon        = "\ue7fd",
                        Title       = "Customer Details",
                        Description = "Manage Customer Details",
                        Tags        = new[] { "Customer", "type", "hr" }
                    },
                    new Example
                    {
                        Name        = "Membership Types",
                        Path        = "/MembershipTypeList",
                        Icon        = "\ue7fd",
                        Title       = "Membership Types",
                        Description = "Manage membership type configurations",
                        Tags        = new[] { "membership", "type", "hr" }
                    },
                     // ─────────────────────────────────────────
            // 1b. To-Do List
            // ─────────────────────────────────────────
            new Example
            {
                Name        = "To Do List",
                Path        = "/TodoDashboard",
                Icon        = "\ue8ef",
                Title       = "To-Do List Dashboard",
                Description = "Assign, follow up and close work items with branch, role and person-level targeting, activity history and an admin audit view",
                Tags        = new[] { "todo", "task", "dashboard", "followup", "activity" }
            },

                }
            },
 
            // ─────────────────────────────────────────
            // 4. Products & Inventory
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Catalog & Inventory",
                Icon = "\ue8d2",
                Children = new[]
                {
                    // ── Item Attributes (nested) ──
                    new Example
                    {
                        Name        = "Item Attributes",
                        Icon        = "\ue8d2",
                        Title       = "Item Attributes",
                        Description = "Manage product attributes like colors, groups and designs",
                        Tags        = new[] { "attribute", "product", "inventory" },
                        Children    = new[]
                        {
                            new Example
                            {
                                Name        = "Colors",
                                Path        = "/ColorsList",
                                Icon        = "\ue3e8",
                                Title       = "Colors",
                                Description = "Manage product colors",
                                Tags        = new[] { "color", "attribute" }
                            },
                            new Example
                            {
                                Name        = "Groups",
                                Path        = "/GroupsList",
                                Icon        = "\ue7fd",
                                Title       = "Groups",
                                Description = "Manage product groups",
                                Tags        = new[] { "group", "attribute" }
                            },
                            new Example
                            {
                                Name        = "Products",
                                Path        = "/SubGroupsList",
                                Icon        = "\ue5db",
                                Title       = "SubGroups",
                                Description = "Manage product sub-groups",
                                Tags        = new[] { "subgroup", "attribute" }
                            },
                            new Example
                            {
                                Name        = "Sub Products",
                                Path        = "/DesignsList",
                                Icon        = "\ue41f",
                                Title       = "Designs",
                                Description = "Manage product designs per sub-product",
                                Tags        = new[] { "design", "attribute", "style" }
                            },
                            new Example
                            {
                                Name        = "Measurement Units",
                                Path        = "/MesurementUnitsList",
                                Icon        = "\ue41c",
                                Title       = "Measurement Units",
                                Description = "Manage measurement units",
                                Tags        = new[] { "unit", "measure", "attribute" }
                            },
                            new Example
                            {
                                Name        = "Items",
                                Path        = "/ItemsList",
                                Icon        = "\ue1bd",
                                Title       = "Items",
                                Description = "Manage inventory items",
                                Tags        = new[] { "item", "inventory", "product" }
                            },
                            new Example
                            {
                                Name        = "Sizes",
                                Path        = "/SizesList",
                                Icon        = "\ue8d2",
                                Title       = "Sizes",
                                Description = "Manage product size variants",
                                Tags        = new[] { "size", "variant", "inventory" }
                            }
                        }
                    },
                    new Example
                    {
                        Name        = "Stock Opening",
                        Path        = "/StockOpeningList",
                        Icon        = "\ue8f9",
                        Title       = "Stock Opening",
                        Description = "Create and review opening stock batches",
                        Tags        = new[] { "stock", "opening", "inventory" }
                    },
                }
            },
  
            // ─────────────────────────────────────────
            // 5. Purchases
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Purchases",
                Icon = "\ue8cc",
                Children = new[]
                {
                    // ── Orders & Invoices ──
                    
                    new Example
                    {
                        Name        = "Purchase",
                        Path        = "/PurchaseList",
                        Icon        = "\ue8cc",
                        Title       = "Purchase Entry",
                        Description = "Create and track purchase entries",
                        Tags        = new[] { "purchase", "entry" }
                    },
                    new Example
                    {
                        Name        = "Purchase Drafts",
                        Path        = "/PurchaseDraftList",
                        Icon        = "\ue8cc",
                        Title       = "Purchase Drafts",
                        Description = "Manage draft purchase entries before posting",
                        Tags        = new[] { "draft", "purchase" }
                    },
                   
                   

                    // ── Other ──
                    new Example
                    {
                        Name        = "Barcode Print",
                        Path        = "/BarcodePrint",
                        Icon        = "\ue873",
                        Title       = "Barcode Print",
                        Description = "Print barcodes for inventory items",
                        Tags        = new[] { "barcode", "print", "inventory" }
                    }
                }
            },

            // ─────────────────────────────────────────
            // Transfer
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Stock Transfers",
                Icon = "\ue40a",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "New Transfer",
                        Path        = "/ItemTransferEntry",
                        Icon        = "\ue40a",
                        Title       = "New Item Transfer",
                        Description = "Create a new item transfer between stores",
                        Tags        = new[] { "transfer", "new", "item", "dispatch" }
                    },
                    new Example
                    {
                        Name        = "Transfer List",
                        Path        = "/ItemsTransferList",
                        Icon        = "\ue40a",
                        Title       = "Items Transfer List",
                        Description = "View all item transfers",
                        Tags        = new[] { "items", "transfer", "inventory" }
                    },
                    new Example
                    {
                        Name        = "Dispatch",
                        Path        = "/UndispatchedTransferList",
                        Icon        = "\ue40a",
                        Title       = "Undispatched Transfer List",
                        Description = "Manage transfers pending dispatch",
                        Tags        = new[] { "transfer", "undispatched", "inventory" }
                    },
                    new Example
                    {
                        Name        = "TR Receive",
                        Path        = "/DispatchedTransferList",
                        Icon        = "\ue40a",
                        Title       = "Receive Transfer",
                        Description = "Manage completed dispatched transfers",
                        Tags        = new[] { "transfer", "dispatched", "inventory" }
                    },
                    new Example
                    {
                        Name        = "Requisition",
                        Path        = "/InvRequisitionList",
                        Icon        = "\ue873",
                        Title       = "Requisition",
                        Description = "Manage inventory requisitions",
                        Tags        = new[] { "requisition", "order", "purchase" }
                    }
                }
            },

            // ─────────────────────────────────────────
            // 6. Sales
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Sales & Expense",
                Icon = "\ue558",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "POS",
                        Path        = "/SalesPOS",
                        Icon        = "\ue558",
                        Title       = "POS",
                        Description = "Manage vendor and supplier records",
                        Tags        = new[] { "supplier", "vendor" }
                    },
                    new Example
                    {
                        Name        = "Day-End Closing",
                        Path        = "/CounterClosing",
                        Icon        = "\ue558",
                        Title       = "Day-End Closing",
                        Description = "Manage vendor and supplier records",
                        Tags        = new[] { "supplier", "vendor" }
                    }
                }
            },
 
            // ─────────────────────────────────────────
            // 6. Suppliers
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Suppliers",
                Icon = "\ue558",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "Suppliers",
                        Path        = "/SuppliersList",
                        Icon        = "\ue558",
                        Title       = "Suppliers",
                        Description = "Manage vendor and supplier records",
                        Tags        = new[] { "supplier", "vendor" }
                    },
                    new Example
                    {
                        Name        = "Supplier Payments",
                        Path        = "/SupplierPaymentsList",
                        Icon        = "\ue8a1",
                        Title       = "Supplier Payments",
                        Description = "Record and track payments to suppliers",
                        Tags        = new[] { "payment", "supplier", "finance" }
                    },
                    new Example
                    {
                        Name        = "Supplier Ledger",
                        Path        = "/SupplierLedger",
                        Icon        = "\ue8f4",
                        Title       = "Supplier Ledger",
                        Description = "View supplier account statements",
                        Tags        = new[] { "ledger", "supplier", "statement" }
                    },
                    new Example
                    {
                        Name        = "Outstanding",
                        Path        = "/SupplierOutstanding",
                        Icon        = "\ue85d",
                        Title       = "Supplier Outstanding",
                        Description = "View outstanding balances per supplier",
                        Tags        = new[] { "outstanding", "balance", "supplier" }
                    }
                }
            },
 
            // ─────────────────────────────────────────
            // 7. Accounting Setup
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Accounting Transaction",
                Icon = "\ue8b0",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "MFS / POS Setup",
                        Path        = "/FinancialAccountsList",
                        Icon        = "\ue8b0",
                        Title       = "MFS / POS Setup",
                        Description = "Organize accounts into categories and groups",
                        Tags        = new[] { "account", "group", "finance", "coa" }
                    },
                    new Example
                    {
                        Name        = "Chart of Accounts",
                        Path        = "/ChartOfAccountsList",
                        Icon        = "\ue8b0",
                        Title       = "Chart of Accounts",
                        Description = "Manage the general ledger chart of accounts (groups and posting accounts) with nature and party types",
                        Tags        = new[] { "account", "chart", "ledger", "coa", "accounting" }
                    },
                    new Example
                    {
                        Name        = "Bank Account",
                        Path        = "/BanksList",
                        Icon        = "\ue8b0",
                        Title       = "Bank Account",
                        Description = "Organize accounts into categories and groups",
                        Tags        = new[] { "account", "group", "finance", "coa" }
                    },
                    new Example
                    {
                        Name        = "Expense Entry",
                        Path        = "/DailyExpenses",
                        Icon        = "\ue8b0",
                        Title       = "Expense Entry",
                        Description = "Record and track daily business expenses",
                        Tags        = new[] { "expense", "daily", "billing", "finance" }
                    },
                    new Example
                    {
                        Name        = "Verify Expense",
                        Path        = "/PostLedger",
                        Icon        = "\ue8b0",
                        Title       = "Verify Expense",
                        Description = "Review and post the day's daily expenses to the general ledger",
                        Tags        = new[] { "ledger", "post", "expense", "finance", "gl", "voucher" }
                    },
                    new Example
                    {
                        Name        = "Opening Balance",
                        Path        = "/OpeningBalance",
                        Icon        = "\ue8b0",
                        Title       = "Opening Balance",
                        Description = "Post one balanced opening-balance voucher per branch and fiscal year",
                        Tags        = new[] { "opening", "balance", "ledger", "finance", "accounting", "voucher" }
                    },
                    new Example
                    {
                        Name        = "Manual Journal",
                        Path        = "/ManualJournalList",
                        Icon        = "\ue8b0",
                        Title       = "Manual Journal",
                        Description = "Enter, post and reverse balanced double-entry journals (JRN) by hand",
                        Tags        = new[] { "journal", "voucher", "ledger", "finance", "accounting", "manual", "jrn" }
                    },
                    new Example
                    {
                        Name        = "Contra Entry",
                        Path        = "/ContraEntry",
                        Icon        = "\ue8b0",
                        Title       = "Contra Entry",
                        Description = "Transfer Cash to Bank, Bank to Cash, or Bank to Bank between ledgers",
                        Tags        = new[] { "contra", "cash", "bank", "transfer", "accounting" }
                    },
                    new Example
                    {
                        Name        = "POS / MFS Settlement",
                        Path        = "/PosSettlement",
                        Icon        = "\ue8b0",
                        Title       = "POS / MFS Settlement",
                        Description = "Settle POS and MFS transactions to bank with commission split",
                        Tags        = new[] { "pos", "mfs", "settlement", "bank", "commission" }
                    },
                    new Example
                    {
                        Name        = "Cash Swap",
                        Path        = "/CashSwap",
                        Icon        = "\ue8b0",
                        Title       = "Cash Swap",
                        Description = "Send cash between branches in transit until receiver accepts",
                        Tags        = new[] { "cash", "swap", "branch", "transfer" }
                    },
                    new Example
                    {
                        Name        = "Branch Loan",
                        Path        = "/BranchLoan",
                        Icon        = "\ue8b0",
                        Title       = "Branch Loan",
                        Description = "Issue temporary inter-branch loans with accept and repay",
                        Tags        = new[] { "loan", "branch", "inter-branch" }
                    }
                }
            },
            new Example
            {
                Name = "CRM",
                Icon = "\ue8b0",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "Customer Management",
                        Path        = "/CustomerDetailsList",
                        Icon        = "\ue8b0",
                        Title       = "Customer Management",
                        Description = "Organize accounts into categories and groups",
                        Tags        = new[] { "account", "group", "finance", "coa" }
                    }
                }
            },
 
            // ─────────────────────────────────────────
            // 9. Stock Reports
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Stock Report",
                Icon = "\ue8f9",
                Children = new[]
                {
                     new Example
                    {
                        Name        = "Current Stock",
                        Path        = "/CurrentStockReport",
                        Icon        = "\ue8f9",
                        Title       = "Current Stock Report",
                        Description = "Current stock quantity and value by branch, group and product type",
                        Tags        = new[] { "stock", "current", "inventory", "report" }
                    },
                     new Example
                    {
                        Name        = "Stock Ledger",
                        Path        = "/StockLedger",
                        Icon        = "\ue8f9",
                        Title       = "Stock Ledger",
                        Description = "View opening stock, receipts, issues and closing stock by store",
                        Tags        = new[] { "stock", "ledger", "inventory", "opening", "closing", "receive", "issue" }
                    },
                    new Example
                    {
                        Name        = "Item Statement",
                        Path        = "/ItemStatement",
                        Icon        = "\ue8f9",
                        Title       = "Item Statement",
                        Description = "Comprehensive item statement: per-size branch matrix of purchases, sales, transfers, returns and adjustments with opening/closing balances",
                        Tags        = new[] { "item", "statement", "stock", "branch", "matrix", "transaction" }
                    },
                    new Example
                    {
                        Name        = "Profit / Loss",
                        Path        = "/ProfitLossReport",
                        Icon        = "\ue8f9",
                        Title       = "Profit / Loss Report",
                        Description = "Per-item profit & loss: total in, total out, average purchase price and total sale",
                        Tags        = new[] { "profit", "loss", "report", "item" }
                    },
                    new Example
                    {
                        Name        = "Booking Report",
                        Path        = "/BookingReport",
                        Icon        = "\ue8f9",
                        Title       = "Booking Report",
                        Description = "Currently booked (not yet delivered) invoices with rate, quantity, gross, discount, paid and due",
                        Tags        = new[] { "booking", "report", "invoice", "due" }
                    },
                    new Example
                    {
                        Name        = "Customer-wise Sales Report",
                        Path        = "/CustomerSalesReport",
                        Icon        = "\ue8f9",
                        Title       = "Customer-wise Sales Report",
                        Description = "Customer purchase overview with drill-down: lifetime spend, invoice history, itemized lines, receipt preview and print/PDF",
                        Tags        = new[] { "sales", "report", "customer", "summary", "receipt", "drill-down" }
                    },
                    new Example
                    {
                        Name        = "Customer-wise Sales Detail",
                        Path        = "/CustomerWiseSalesDetailReport",
                        Icon        = "\ue8f9",
                        Title       = "Customer-wise Sales - Detail Report",
                        Description = "Item level sales grouped by customer and invoice, with per-customer subtotals and a grand total",
                        Tags        = new[] { "sales", "report", "customer", "detail", "invoice" }
                    },
                    new Example
                    {
                        Name        = "Exchange Report",
                        Path        = "/ExchangeReport",
                        Icon        = "\ue8f9",
                        Title       = "Exchange Report",
                        Description = "Item exchanges showing old and new invoice, returned and replacement items, adjustment and amount paid",
                        Tags        = new[] { "exchange", "report", "return", "adjustment", "sales" }
                    },
                    new Example
                    {
                        Name        = "Group-wise Sales Summary",
                        Path        = "/GroupWiseSalesSummaryReport",
                        Icon        = "\ue8f9",
                        Title       = "Group-wise Sales Summary Report",
                        Description = "Net sales (after discount) per product group split across the HLS, GEC and BTB branches, with a computed grand total",
                        Tags        = new[] { "sales", "report", "group", "summary", "branch", "discount" }
                    },
                    new Example
                    {
                        Name        = "Group-wise Sales Details",
                        Path        = "/GroupWiseSalesDetailsReport",
                        Icon        = "\ue8f9",
                        Title       = "Group-wise Sales - Details Report",
                        Description = "SubProduct level net sales (after discount) per product group split across the HLS, GEC and BTB branches, with per-block subtotals and a computed grand total",
                        Tags        = new[] { "sales", "report", "group", "details", "subproduct", "branch" }
                    },
                    new Example
                    {
                        Name        = "Invoice-wise Sale Summary",
                        Path        = "/InvoiceWiseSaleSummaryReport",
                        Icon        = "\ue8f9",
                        Title       = "Invoice-wise Sale Summary Report",
                        Description = "Per-invoice gross, discount, vat, net, cash, card and due amounts grouped by the user who made the sale, with per-user subtotals and a grand total",
                        Tags        = new[] { "sales", "report", "invoice", "summary", "cash", "due" }
                    },
                    new Example
                    {
                        Name        = "Pay Type-wise Sales Details",
                        Path        = "/PayTypeWiseSalesDetailsReport",
                        Icon        = "\ue8f9",
                        Title       = "Pay Type-wise Sales - Details Report",
                        Description = "Per-invoice net, exchange and payment split across cash, CityPOS, DBBLPOS, Bkash and Nagad with dues, grouped by date with a DaySum per day and a grand total",
                        Tags        = new[] { "sales", "report", "payment", "details", "cash", "bkash", "nagad" }
                    },
                    new Example
                    {
                        Name        = "Purchase Detail",
                        Path        = "/PurchaseDetailReport",
                        Icon        = "\ue8f9",
                        Title       = "Purchase Detail Report",
                        Description = "Purchase challan with per-item cost breakdown (product, carrying, transport, operation, VAT), quantity, purchase total and sale total grouped by bill and product group",
                        Tags        = new[] { "purchase", "report", "challan", "cost", "supplier", "detail" }
                    },
                    new Example
                    {
                        Name        = "Salesman-wise Detailed",
                        Path        = "/SalesmanWiseDetailedReport",
                        Icon        = "\ue8f9",
                        Title       = "Salesman-wise Detailed Report",
                        Description = "Item-level sales grouped by salesman with gross, campaign and invoice discounts, exchange, net paid and dues per invoice, with per-salesman subtotals and a grand total",
                        Tags        = new[] { "sales", "report", "salesman", "detail", "invoice", "exchange", "due" }
                    },
                    new Example
                    {
                        Name        = "Salesman-wise Summary",
                        Path        = "/SalesmanWiseSummaryReport",
                        Icon        = "\ue8f9",
                        Title       = "Salesman-wise Summary Report",
                        Description = "Sales grouped by salesman and date with product-group totals, discount percentage and amount, exchange and net paid, with per-day DaySum and per-salesman subtotals",
                        Tags        = new[] { "sales", "report", "salesman", "summary", "product", "discount" }
                    },
                    new Example
                    {
                        Name        = "Sales Comparison Report",
                        Path        = "/SalesComparisonReport",
                        Icon        = "\ue8f9",
                        Title       = "Sales Comparison Report",
                        Description = "Per-period (day/month) gross, discount and net sales for each selected branch with a combined total column and a YTD row",
                        Tags        = new[] { "sales", "report", "branch", "comparison", "discount", "ytd" }
                    },
                    new Example
                    {
                        Name        = "Sales SV Report",
                        Path        = "/SalesSvReport",
                        Icon        = "\ue8f9",
                        Title       = "Sales SV Report",
                        Description = "Daily SV target vs flagged fully-paid sales totals and snapshotted group VAT",
                        Tags        = new[] { "sales", "sv", "report", "vat", "target" }
                    },
                    new Example
                    {
                        Name        = "Sales & Booking Report",
                        Path        = "/SalesBookingReport",
                        Icon        = "\ue8f9",
                        Title       = "Sales & Booking Report",
                        Description = "Branch-wise sales, exchanges and new bookings with item/salesman lines, payment breakdown, dues and a collection summary",
                        Tags        = new[] { "sales", "booking", "report", "branch", "collection", "exchange" }
                    },
                    new Example
                    {
                        Name        = "Sale Analysis Report",
                        Path        = "/SaleAnalysisReport",
                        Icon        = "\ue8f9",
                        Title       = "Sale Analysis Report (Fast / Slow Selling)",
                        Description = "Fast and slow selling items by branch with item, group, origin, catalogue and color filters, period thresholds, KPIs and a branch pivot, PDF export",
                        Tags        = new[] { "sale", "analysis", "fast", "slow", "selling", "report", "branch", "pivot" }
                    },
                    new Example
                    {
                        Name        = "Collection Summary",
                        Path        = "/CollectionSummaryReport",
                        Icon        = "\ue8f9",
                        Title       = "Collection Summary",
                        Description = "Invoice-wise collection & payment mode report with channel-wise totals",
                        Tags        = new[] { "collection", "payment", "report", "branch", "invoice" }
                    },
                    new Example
                    {
                        Name        = "Stock Aging",
                        Path        = "/StockAgingReport",
                        Icon        = "\ue8f9",
                        Title       = "Stock Aging Report",
                        Description = "Stock aging matrix with transfer/dead-stock/broken-size-run actions",
                        Tags        = new[] { "stock", "aging", "transfer", "report", "branch" }
                    },
                    new Example
                    {
                        Name        = "Stock Audit",
                        Path        = "/StockAudit",
                        Icon        = "\ue8f9",
                        Title       = "Stock Audit",
                        Description = "Blind stock audit with recount, manager/director approval and voucher posting",
                        Tags        = new[] { "stock", "audit", "count", "voucher" }
                    }
                }
            },
 
            // ─────────────────────────────────────────
            // 9b. Accounting Reports
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Financial & Accounting Reports",
                Icon = "\ue8b0",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "Trial Balance",
                        Path        = "/AccountingTrialBalance",
                        Icon        = "\ue8b0",
                        Title       = "Trial Balance",
                        Description = "Trial balance for a date range with branch filter: opening, period debit, period credit and closing",
                        Tags        = new[] { "trial", "balance", "accounting", "report" }
                    },
                    new Example
                    {
                        Name        = "General Ledger",
                        Path        = "/AccountingGeneralLedger",
                        Icon        = "\ue8b0",
                        Title       = "General Ledger",
                        Description = "Posted general ledger entries by date range and branch: voucher, account, party, debit, credit and net",
                        Tags        = new[] { "ledger", "general", "accounting", "report" }
                    },
                    new Example
                    {
                        Name        = "Ledger Report",
                        Path        = "/LedgerReport",
                        Icon        = "\ue8b0",
                        Title       = "Ledger Report",
                        Description = "Parent ledger statement for a date range: branch, source document, IN, OUT and the running balance per branch",
                        Tags        = new[] { "ledger", "balance", "accounting", "report", "cash" }
                    },
                    new Example
                    {
                        Name        = "Party Balance",
                        Path        = "/AccountingPartyBalance",
                        Icon        = "\ue8b0",
                        Title       = "Party Balance",
                        Description = "Outstanding balances per party and account: receivables, payables and advances",
                        Tags        = new[] { "party", "balance", "outstanding", "accounting", "report" }
                    },
                    new Example
                    {
                        Name        = "Balance Rollup",
                        Path        = "/AccountingBalanceRollup",
                        Icon        = "\ue8b0",
                        Title       = "Balance Rollup (Group Summary)",
                        Description = "Group-level totals per period (Tally Group Summary style)",
                        Tags        = new[] { "rollup", "group", "summary", "accounting", "report" }
                    }
                }
            },

            // ─────────────────────────────────────────
            // 10. Security & Access
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Security & Access",
                Icon = "\ue897",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "Group Roles",
                        Path        = "/GroupRoleList",
                        Icon        = "\ue8d3",
                        Title       = "Group Roles",
                        Description = "Define roles and permissions",
                        Tags        = new[] { "role", "permission", "security" }
                    },
                    new Example
                    {
                        Name        = "User Groups",
                        Path        = "/UserGroupList",
                        Icon        = "\ue7fd",
                        Title       = "User Group Assignment",
                        Description = "Assign users to security groups",
                        Tags        = new[] { "user", "group", "assignment", "access" }
                    },
                    new Example
                    {
                        Name        = "Route Permissions",
                        Path        = "/GroupRoutePermissionAdd",
                        Icon        = "\ue7fd",
                        Title       = "Route Permissions",
                        Description = "Control menu and page access per group",
                        Tags        = new[] { "route", "permission", "group", "access" }
                    },
                    new Example
                    {
                        Name        = "Action Permissions",
                        Path        = "/GroupActionPermissionsAdd",
                        Icon        = "\ue7fd",
                        Title       = "Action Permissions",
                        Description = "Control feature-level actions per group",
                        Tags        = new[] { "action", "permission", "group", "security" }
                    }
                }
            },
 
            // ─────────────────────────────────────────
            // 11. Appearance
            // ─────────────────────────────────────────
            new Example
            {
                Name = "Appearance",
                Icon = "\ue3e8",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "Colors",
                        Path        = "/ColorsList",
                        Icon        = "\ue3e8",
                        Title       = "Color Settings",
                        Description = "Customize application color theme",
                        Tags        = new[] { "theme", "color", "appearance" }
                    }
                }
            },
            // Settings
            new Example
            {
                Name = "System & Logs",
                Icon = "\ue8b8",
                Children = new[]
                {
                    new Example
                    {
                        Name        = "SMS Settings",
                        Path        = "/SmsSettings",
                        Icon        = "\ue0b0",
                        Title       = "SMS Settings",
                        Description = "Configure SMS provider and message templates",
                        Tags        = new[] { "sms", "settings", "template", "notification" }
                    },
                    new Example
                    {
                        Name        = "SMS Log",
                        Path        = "/SmsLog",
                        Icon        = "\ue88e",
                        Title       = "SMS Log",
                        Description = "View sent SMS delivery log",
                        Tags        = new[] { "sms", "log", "delivery", "history" }
                    },
                    new Example
                    {
                        Name        = "Audit Log",
                        Path        = "/AuditLog",
                        Icon        = "\ue88e",
                        Title       = "Audit Log",
                        Description = "View before/after history of critical records",
                        Tags        = new[] { "audit", "history", "log", "changes" }
                    }
                }
            }
        };

        public IEnumerable<Example> Examples => allExamples;

        public IEnumerable<Example> Filter(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return allExamples;

            term = term.Trim();

            bool contains(string? value)
                => !string.IsNullOrEmpty(value) && value.Contains(term, StringComparison.OrdinalIgnoreCase);

            bool matchesItem(Example item)
                => contains(item.Name) ||
                   contains(item.Title) ||
                   contains(item.Description) ||
                   (item.Tags?.Any(contains) ?? false);

            bool matchesCategoryOrChildren(Example category)
            {
                if (matchesItem(category))
                    return true;

                if (category.Children == null)
                    return false;

                return category.Children.Any(matchesItem);
            }

            return allExamples
                .Where(matchesCategoryOrChildren)
                .Select(cat => new Example
                {
                    Name = cat.Name,
                    Path = cat.Path,
                    Icon = cat.Icon,
                    Title = cat.Title,
                    Description = cat.Description,
                    Tags = cat.Tags,
                    Expanded = true,
                    Children = cat.Children?
                        .Where(matchesItem)
                        .Select(child => new Example
                        {
                            Name = child.Name,
                            Path = child.Path,
                            Icon = child.Icon,
                            Title = child.Title,
                            Description = child.Description,
                            Tags = child.Tags,
                            Expanded = true
                        })
                        .ToArray()
                })
                .ToList();
        }

        public Example? FindCurrent(Uri uri)
        {
            string path = uri.AbsolutePath.TrimEnd('/');

            IEnumerable<Example> Flatten(IEnumerable<Example> items)
            {
                foreach (var item in items)
                {
                    yield return item;
                    if (item.Children != null)
                    {
                        foreach (var child in Flatten(item.Children))
                            yield return child;
                    }
                }
            }

            return Flatten(allExamples)
                .FirstOrDefault(e =>
                    e.Path != null &&
                    (string.Equals(e.Path.TrimStart('/'), path, StringComparison.OrdinalIgnoreCase) ||
                     string.Equals("/" + e.Path.TrimStart('/'), path, StringComparison.OrdinalIgnoreCase)));
        }

        public string TitleFor(Example? example)
        {
            if (example == null || example.Name == "Dashboard")
            {
                return "ERP System | Dashboard";
            }

            return example.Title ?? $"{example.Name} | ERP System";
        }

        public string DescriptionFor(Example? example)
        {
            return example?.Description
                ?? "Modern ERP application built with Blazor – manage company, employees, accounts, purchases, vouchers and more.";
        }
    }
}