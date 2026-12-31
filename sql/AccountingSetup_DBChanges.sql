/* Accounting schema + master data for AFiS (dev AFiSDB) */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

-- ===== acc_account schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_account]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_account](
	[account_id] [int] IDENTITY(1,1) NOT NULL,
	[company_id] [smallint] NOT NULL,
	[parent_id] [int] NULL,
	[code] [varchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[name] [nvarchar](200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[nature] [varchar](10) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[is_group] [bit] NOT NULL,
	[requires_party] [bit] NOT NULL,
	[requires_branch] [bit] NOT NULL,
	[is_cash_bank] [bit] NOT NULL,
	[is_active] [bit] NOT NULL,
	[created_at] [datetime2](0) NOT NULL
) ON [PRIMARY]
END
GO

-- ===== acc_account_party_type schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_account_party_type]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_account_party_type](
	[account_id] [int] NOT NULL,
	[party_type] [varchar](10) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL
) ON [PRIMARY]
END
GO

-- ===== acc_audit_log schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_audit_log]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_audit_log](
	[audit_id] [bigint] IDENTITY(1,1) NOT NULL,
	[table_name] [sysname] COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[op] [char](1) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[row_id] [bigint] NULL,
	[old_data] [nvarchar](max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[new_data] [nvarchar](max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[changed_by] [nvarchar](128) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[changed_at] [datetime2](3) NOT NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END
GO

-- ===== acc_branch schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_branch]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_branch](
	[branch_id] [smallint] IDENTITY(1,1) NOT NULL,
	[company_id] [smallint] NOT NULL,
	[code] [varchar](10) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[name] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[branch_kind] [varchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[is_active] [bit] NOT NULL
) ON [PRIMARY]
END
GO

-- ===== acc_company schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_company]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_company](
	[company_id] [smallint] IDENTITY(1,1) NOT NULL,
	[code] [varchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[name] [nvarchar](200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[base_currency] [char](3) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[created_at] [datetime2](0) NOT NULL
) ON [PRIMARY]
END
GO

-- ===== acc_fiscal_period schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_fiscal_period]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_fiscal_period](
	[period_id] [int] IDENTITY(1,1) NOT NULL,
	[company_id] [smallint] NOT NULL,
	[fiscal_year_id] [smallint] NOT NULL,
	[period_no] [smallint] NOT NULL,
	[start_date] [date] NOT NULL,
	[end_date] [date] NOT NULL,
	[status] [varchar](10) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL
) ON [PRIMARY]
END
GO

-- ===== acc_fiscal_year schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_fiscal_year]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_fiscal_year](
	[fiscal_year_id] [smallint] IDENTITY(1,1) NOT NULL,
	[company_id] [smallint] NOT NULL,
	[code] [varchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[start_date] [date] NOT NULL,
	[end_date] [date] NOT NULL
) ON [PRIMARY]
END
GO

-- ===== acc_journal_entry schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_journal_entry]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_journal_entry](
	[entry_id] [bigint] IDENTITY(1,1) NOT NULL,
	[company_id] [smallint] NOT NULL,
	[voucher_type_id] [smallint] NOT NULL,
	[branch_id] [smallint] NOT NULL,
	[fiscal_year_id] [smallint] NOT NULL,
	[period_id] [int] NOT NULL,
	[voucher_no] [int] NULL,
	[entry_date] [date] NOT NULL,
	[narration] [nvarchar](1000) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[reference_no] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[source_system] [varchar](30) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[source_ref] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[status] [varchar](10) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[reversal_of] [bigint] NULL,
	[created_by] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[created_at] [datetime2](0) NOT NULL,
	[posted_by] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[posted_at] [datetime2](0) NULL
) ON [PRIMARY]
END
GO

-- ===== acc_journal_line schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_journal_line]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_journal_line](
	[line_id] [bigint] IDENTITY(1,1) NOT NULL,
	[entry_id] [bigint] NOT NULL,
	[line_no] [smallint] NOT NULL,
	[account_id] [int] NOT NULL,
	[branch_id] [smallint] NULL,
	[party_id] [int] NULL,
	[debit] [decimal](18, 2) NOT NULL,
	[credit] [decimal](18, 2) NOT NULL,
	[memo] [nvarchar](300) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
) ON [PRIMARY]
END
GO

-- ===== acc_legacy_ledger_map schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_legacy_ledger_map]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_legacy_ledger_map](
	[company_id] [smallint] NOT NULL,
	[tally_ledger_name] [nvarchar](200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[tally_parent_group] [nvarchar](200) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[account_id] [int] NOT NULL,
	[branch_id] [smallint] NULL,
	[party_id] [int] NULL,
	[notes] [nvarchar](300) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
) ON [PRIMARY]
END
GO

-- ===== acc_party schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_party]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_party](
	[party_id] [int] IDENTITY(1,1) NOT NULL,
	[company_id] [smallint] NOT NULL,
	[party_type] [varchar](10) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[code] [nvarchar](30) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[name] [nvarchar](200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[home_branch_id] [smallint] NULL,
	[phone] [varchar](30) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[is_active] [bit] NOT NULL,
	[created_at] [datetime2](0) NOT NULL
) ON [PRIMARY]
END
GO

-- ===== acc_voucher_sequence schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_voucher_sequence]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_voucher_sequence](
	[company_id] [smallint] NOT NULL,
	[voucher_type_id] [smallint] NOT NULL,
	[fiscal_year_id] [smallint] NOT NULL,
	[branch_id] [smallint] NOT NULL,
	[last_no] [int] NOT NULL
) ON [PRIMARY]
END
GO

-- ===== acc_voucher_type schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[acc_voucher_type]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[acc_voucher_type](
	[voucher_type_id] [smallint] IDENTITY(1,1) NOT NULL,
	[code] [varchar](10) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[name] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL
) ON [PRIMARY]
END
GO

-- ===== AccBranchLoan schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AccBranchLoan]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[AccBranchLoan](
	[LoanId] [int] IDENTITY(1,1) NOT NULL,
	[LoanNo] [nvarchar](30) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[SenderStoreId] [int] NOT NULL,
	[ReceiverStoreId] [int] NOT NULL,
	[SenderBranchCode] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[ReceiverBranchCode] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Amount] [decimal](18, 2) NOT NULL,
	[RemainingAmount] [decimal](18, 2) NOT NULL,
	[Status] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Remarks] [nvarchar](500) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[SentBy] [int] NOT NULL,
	[SentDate] [datetime] NOT NULL,
	[AcceptedBy] [int] NULL,
	[AcceptedDate] [datetime] NULL,
	[SendEntryId] [bigint] NULL,
	[AcceptEntryId] [bigint] NULL,
	[RejectedBy] [int] NULL,
	[RejectedDate] [datetime] NULL,
	[RejectReason] [nvarchar](300) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
) ON [PRIMARY]
END
GO

-- ===== AccBranchLoanRepayment schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AccBranchLoanRepayment]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[AccBranchLoanRepayment](
	[RepaymentId] [int] IDENTITY(1,1) NOT NULL,
	[LoanId] [int] NOT NULL,
	[Amount] [decimal](18, 2) NOT NULL,
	[EntryId] [bigint] NULL,
	[CreatedBy] [int] NOT NULL,
	[CreatedDate] [datetime] NOT NULL
) ON [PRIMARY]
END
GO

-- ===== AccCashSwap schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AccCashSwap]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[AccCashSwap](
	[SwapId] [int] IDENTITY(1,1) NOT NULL,
	[SwapNo] [nvarchar](30) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[FromStoreId] [int] NOT NULL,
	[ToStoreId] [int] NOT NULL,
	[FromBranchCode] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[ToBranchCode] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Amount] [decimal](18, 2) NOT NULL,
	[Remarks] [nvarchar](500) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[Status] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[SendEntryId] [bigint] NULL,
	[ReceiveEntryId] [bigint] NULL,
	[SentBy] [int] NOT NULL,
	[SentDate] [datetime] NOT NULL,
	[ReceivedBy] [int] NULL,
	[ReceivedDate] [datetime] NULL,
	[CancelledBy] [int] NULL,
	[CancelledDate] [datetime] NULL,
	[RejectedBy] [int] NULL,
	[RejectedDate] [datetime] NULL,
	[RejectReason] [nvarchar](300) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
) ON [PRIMARY]
END
GO

-- ===== AccSettlement schema =====
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AccSettlement]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[AccSettlement](
	[SettlementId] [int] IDENTITY(1,1) NOT NULL,
	[PaymentTransactionId] [int] NOT NULL,
	[StoreId] [int] NOT NULL,
	[BranchCode] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[InvoiceNo] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[TransactionDate] [date] NOT NULL,
	[ChannelFinancialAccountId] [int] NOT NULL,
	[ChannelLedgerCode] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[SettlementAmount] [decimal](18, 2) NOT NULL,
	[TransferAmount] [decimal](18, 2) NOT NULL,
	[CommissionAmount] [decimal](18, 2) NOT NULL,
	[ReceivingFinancialAccountId] [int] NOT NULL,
	[ReceivingLedgerCode] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[CommissionLedgerCode] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[EntryId] [bigint] NULL,
	[Status] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[CreatedBy] [int] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[PostedBy] [int] NULL,
	[PostedDate] [datetime] NULL,
	[SettlementDate] [date] NULL
) ON [PRIMARY]
END
GO

-- DATA SCRIPT FAILED for acc_account: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_account_party_type: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_branch: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_company: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_fiscal_period: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_fiscal_year: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_legacy_ledger_map: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_party: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_voucher_sequence: Multiple ambiguous overloads found for "Script" and the argument count: "1".

-- DATA SCRIPT FAILED for acc_voucher_type: Multiple ambiguous overloads found for "Script" and the argument count: "1".


-- ===== MASTER/LOOKUP DATA =====

-- acc_account: 103 rows
SET IDENTITY_INSERT dbo.acc_account ON;
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (1, 1, NULL, N'1', N'Assets', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (2, 1, NULL, N'2', N'Liabilities', N'LIABILITY', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (3, 1, NULL, N'3', N'Equity', N'EQUITY', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (4, 1, NULL, N'4', N'Income', N'INCOME', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (5, 1, NULL, N'5', N'Expenses', N'EXPENSE', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (6, 1, 1, N'11', N'Current Assets', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (7, 1, 1, N'12', N'Fixed Assets', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (8, 1, 2, N'21', N'Current Liabilities', N'LIABILITY', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (9, 1, 2, N'22', N'Borrowings', N'LIABILITY', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (10, 1, 2, N'290001', N'Suspense A/c', N'LIABILITY', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (11, 1, 3, N'300001', N'Capital', N'EQUITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (12, 1, 3, N'300002', N'Owner Drawings', N'EQUITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (13, 1, 3, N'300003', N'Retained Earnings', N'EQUITY', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (14, 1, 4, N'41', N'Sales', N'INCOME', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (15, 1, 4, N'42', N'Tender / Institutional Income', N'INCOME', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (16, 1, 4, N'43', N'Other Income', N'INCOME', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (17, 1, 5, N'51', N'Cost of Production', N'EXPENSE', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (18, 1, 5, N'52', N'Personnel', N'EXPENSE', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (19, 1, 5, N'53', N'Occupancy & Utilities', N'EXPENSE', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (20, 1, 5, N'54', N'Operating Expenses', N'EXPENSE', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (21, 1, 5, N'55', N'Financial Charges', N'EXPENSE', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (22, 1, 6, N'1110', N'Cash-in-Hand', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (23, 1, 6, N'1120', N'Mobile Financial Services', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (24, 1, 6, N'1130', N'Card/POS Clearing', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (25, 1, 6, N'1140', N'Bank Accounts', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (26, 1, 6, N'1150', N'Staff & Worker Advances/Loans', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (27, 1, 6, N'1160', N'Deposits', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (28, 1, 6, N'1170', N'Loans Given', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (29, 1, 6, N'1180', N'Inventory', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (30, 1, 6, N'1190', N'Trade Receivables', N'ASSET', 1, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (31, 1, 7, N'120001', N'Vehicles', N'ASSET', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (32, 1, 7, N'120002', N'Shop Fit-out & Construction', N'ASSET', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (33, 1, 7, N'120003', N'Machinery & Equipment', N'ASSET', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (34, 1, 8, N'210001', N'Sundry Creditors (Suppliers)', N'LIABILITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (35, 1, 8, N'210002', N'Provident Fund Payable', N'LIABILITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (36, 1, 8, N'210003', N'Worker Security Deposit', N'LIABILITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (37, 1, 8, N'210004', N'Salary & Wages Payable', N'LIABILITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (38, 1, 8, N'210005', N'VAT Payable', N'LIABILITY', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (39, 1, 9, N'220001', N'Cash Credit (CC) Loans', N'LIABILITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (40, 1, 9, N'220002', N'Term Loans', N'LIABILITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (41, 1, 9, N'220003', N'Unsecured Loans Taken', N'LIABILITY', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (42, 1, 14, N'410001', N'Readymade Sales', N'INCOME', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (43, 1, 14, N'410002', N'Tailoring Income', N'INCOME', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (44, 1, 14, N'410003', N'Alteration Income', N'INCOME', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (45, 1, 14, N'410004', N'Fabrics Sales', N'INCOME', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (46, 1, 14, N'410005', N'Button & Accessories Sales', N'INCOME', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (47, 1, 14, N'410006', N'Other Sales', N'INCOME', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (48, 1, 15, N'420001', N'Tender Collection', N'INCOME', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (49, 1, 16, N'430001', N'Jhut (Scrap) Sale', N'INCOME', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (50, 1, 16, N'430002', N'Supplier Discount Received', N'INCOME', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (51, 1, 16, N'430003', N'Kitchen Collection', N'INCOME', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (52, 1, 17, N'510001', N'Raw Material & Fabric Purchase', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (53, 1, 17, N'510002', N'Factory Consumables (Thread/Needle/Velcro)', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (54, 1, 17, N'510003', N'Worker Piece-rate Bill', N'EXPENSE', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (55, 1, 17, N'510004', N'Embroidery / Karchupi Subcontract', N'EXPENSE', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (56, 1, 18, N'520001', N'Staff Salary', N'EXPENSE', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (57, 1, 18, N'520002', N'Festival Bonus', N'EXPENSE', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (58, 1, 18, N'520003', N'Staff Welfare & Entertainment', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (59, 1, 19, N'530001', N'Shop / Factory Rent', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (60, 1, 19, N'530002', N'Electricity', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (61, 1, 19, N'530003', N'Water (WASA)', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (62, 1, 19, N'530004', N'Gas', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (63, 1, 19, N'530005', N'Generator Fuel', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (64, 1, 19, N'530006', N'Internet & Telecom', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (65, 1, 20, N'540001', N'Conveyance / Fare', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (66, 1, 20, N'540002', N'Courier & Freight', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (67, 1, 20, N'540003', N'Repair & Maintenance', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (68, 1, 20, N'540004', N'Stationery & Accessories', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (69, 1, 20, N'540005', N'Packaging (Poly)', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (70, 1, 20, N'540006', N'Goods Wash', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (71, 1, 20, N'540007', N'Guest Entertainment', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (72, 1, 20, N'540008', N'Donation', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (73, 1, 20, N'540009', N'Licenses & Renewals', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (74, 1, 20, N'540010', N'Marketing & Promotion', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (75, 1, 20, N'540011', N'VAT Expense', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (76, 1, 20, N'540012', N'Market Samity / City Corp. Fees', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (77, 1, 21, N'550001', N'Bank Charges', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (78, 1, 21, N'550002', N'MFS / POS Charges', N'EXPENSE', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (79, 1, 21, N'550003', N'Loan Processing Fee & Interest', N'EXPENSE', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (80, 1, 22, N'111001', N'Cash', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (81, 1, 22, N'111002', N'Petty Cash', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (82, 1, 23, N'112001', N'bKash-917', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (83, 1, 23, N'112002', N'bKash-914', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (84, 1, 23, N'112003', N'Rocket Collection', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (85, 1, 24, N'113001', N'CityPOS - GEC', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (86, 1, 24, N'113002', N'DBBL POS Clearing', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (87, 1, 24, N'113003', N'IBBL POS Clearing', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (88, 1, 25, N'114001', N'AIBL Current A/C (mock)', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (89, 1, 25, N'114002', N'City Bank Current A/C (mock)', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (90, 1, 25, N'114003', N'EBL Current A/C (mock)', N'ASSET', 0, 0, 1, 1, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (91, 1, 26, N'115001', N'Staff Advance', N'ASSET', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (92, 1, 26, N'115002', N'Staff Loan', N'ASSET', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (93, 1, 26, N'115003', N'Worker Advance', N'ASSET', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (94, 1, 27, N'116001', N'Tender Security Deposit', N'ASSET', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (95, 1, 28, N'117001', N'Loans Given (Receivable)', N'ASSET', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (96, 1, 29, N'118001', N'Stock-in-Hand', N'ASSET', 0, 0, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (97, 1, 30, N'119001', N'Sundry Debtors', N'ASSET', 0, 1, 1, 0, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (105, 1, 23, N'112004', N'bKash-916', N'ASSET', 0, 0, 1, 0, 1, '2026-10-22T13:16:53.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (106, 1, 22, N'111003', N'Cash in Transit', N'ASSET', 0, 0, 1, 0, 1, '2026-11-25T02:34:51.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (107, 1, 28, N'117002', N'Due from Branches', N'ASSET', 0, 0, 1, 0, 1, '2026-11-25T02:34:55.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (108, 1, 9, N'220004', N'Due to Branches', N'LIABILITY', 0, 0, 1, 0, 1, '2026-11-25T02:34:55.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (1106, 1, 21, N'550004', N'DBBL POS CHARGE Commission', N'EXPENSE', 0, 0, 1, 0, 1, '2026-12-06T18:49:33.000');
INSERT INTO dbo.acc_account ([account_id], [company_id], [parent_id], [code], [name], [nature], [is_group], [requires_party], [requires_branch], [is_cash_bank], [is_active], [created_at]) VALUES (1107, 1, 24, N'113004', N'CityPOS - BTB', N'ASSET', 0, 0, 1, 0, 1, '2026-12-23T09:12:26.000');
SET IDENTITY_INSERT dbo.acc_account OFF;
GO

-- acc_account_party_type: 23 rows
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (11, N'OWNER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (12, N'OWNER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (34, N'SUPPLIER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (35, N'EMPLOYEE');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (35, N'WORKER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (36, N'WORKER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (37, N'EMPLOYEE');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (37, N'WORKER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (39, N'LENDER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (40, N'LENDER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (48, N'CUSTOMER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (50, N'SUPPLIER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (54, N'WORKER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (55, N'SUPPLIER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (56, N'EMPLOYEE');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (57, N'EMPLOYEE');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (57, N'WORKER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (79, N'LENDER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (91, N'EMPLOYEE');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (92, N'EMPLOYEE');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (93, N'WORKER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (94, N'CUSTOMER');
INSERT INTO dbo.acc_account_party_type ([account_id], [party_type]) VALUES (97, N'CUSTOMER');
GO

-- acc_branch: 6 rows
SET IDENTITY_INSERT dbo.acc_branch ON;
INSERT INTO dbo.acc_branch ([branch_id], [company_id], [code], [name], [branch_kind], [is_active]) VALUES (1, 1, N'HO', N'Head Office', N'HEAD_OFFICE', 1);
INSERT INTO dbo.acc_branch ([branch_id], [company_id], [code], [name], [branch_kind], [is_active]) VALUES (2, 1, N'BT', N'BT Shop', N'SHOP', 1);
INSERT INTO dbo.acc_branch ([branch_id], [company_id], [code], [name], [branch_kind], [is_active]) VALUES (3, 1, N'GEC', N'GEC Shop', N'SHOP', 1);
INSERT INTO dbo.acc_branch ([branch_id], [company_id], [code], [name], [branch_kind], [is_active]) VALUES (4, 1, N'HLS', N'HLS Shop', N'SHOP', 1);
INSERT INTO dbo.acc_branch ([branch_id], [company_id], [code], [name], [branch_kind], [is_active]) VALUES (5, 1, N'NM', N'NM Shop', N'SHOP', 1);
INSERT INTO dbo.acc_branch ([branch_id], [company_id], [code], [name], [branch_kind], [is_active]) VALUES (6, 1, N'FAC', N'Factory', N'FACTORY', 1);
SET IDENTITY_INSERT dbo.acc_branch OFF;
GO

-- acc_company: 1 rows
SET IDENTITY_INSERT dbo.acc_company ON;
INSERT INTO dbo.acc_company ([company_id], [code], [name], [base_currency], [created_at]) VALUES (1, N'AFHO', N'Asia Fashion HO', N'BDT', '2026-09-24T19:36:17.000');
SET IDENTITY_INSERT dbo.acc_company OFF;
GO

-- acc_fiscal_period: 24 rows
SET IDENTITY_INSERT dbo.acc_fiscal_period ON;
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (1, 1, 1, 1, '2025-07-01T00:00:00.000', '2025-07-31T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (2, 1, 1, 2, '2025-08-01T00:00:00.000', '2025-08-31T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (3, 1, 1, 3, '2025-09-01T00:00:00.000', '2025-09-30T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (4, 1, 1, 4, '2025-10-01T00:00:00.000', '2025-10-31T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (5, 1, 1, 5, '2025-11-01T00:00:00.000', '2025-11-30T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (6, 1, 1, 6, '2025-12-01T00:00:00.000', '2025-12-31T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (7, 1, 1, 7, '2026-01-01T00:00:00.000', '2026-01-31T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (8, 1, 1, 8, '2026-02-01T00:00:00.000', '2026-02-28T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (9, 1, 1, 9, '2026-03-01T00:00:00.000', '2026-03-31T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (10, 1, 1, 10, '2026-04-01T00:00:00.000', '2026-04-30T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (11, 1, 1, 11, '2026-05-01T00:00:00.000', '2026-05-31T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (12, 1, 1, 12, '2026-06-01T00:00:00.000', '2026-06-30T00:00:00.000', N'CLOSED');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (13, 1, 2, 1, '2026-07-01T00:00:00.000', '2026-07-31T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (14, 1, 2, 2, '2026-08-01T00:00:00.000', '2026-08-31T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (15, 1, 2, 3, '2026-09-01T00:00:00.000', '2026-09-30T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (16, 1, 2, 4, '2026-10-01T00:00:00.000', '2026-10-31T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (17, 1, 2, 5, '2026-11-01T00:00:00.000', '2026-11-30T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (18, 1, 2, 6, '2026-12-01T00:00:00.000', '2026-12-31T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (19, 1, 2, 7, '2027-01-01T00:00:00.000', '2027-01-31T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (20, 1, 2, 8, '2027-02-01T00:00:00.000', '2027-02-28T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (21, 1, 2, 9, '2027-03-01T00:00:00.000', '2027-03-31T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (22, 1, 2, 10, '2027-04-01T00:00:00.000', '2027-04-30T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (23, 1, 2, 11, '2027-05-01T00:00:00.000', '2027-05-31T00:00:00.000', N'OPEN');
INSERT INTO dbo.acc_fiscal_period ([period_id], [company_id], [fiscal_year_id], [period_no], [start_date], [end_date], [status]) VALUES (24, 1, 2, 12, '2027-06-01T00:00:00.000', '2027-06-30T00:00:00.000', N'OPEN');
SET IDENTITY_INSERT dbo.acc_fiscal_period OFF;
GO

-- acc_fiscal_year: 2 rows
SET IDENTITY_INSERT dbo.acc_fiscal_year ON;
INSERT INTO dbo.acc_fiscal_year ([fiscal_year_id], [company_id], [code], [start_date], [end_date]) VALUES (1, 1, N'FY2025-26', '2025-07-01T00:00:00.000', '2026-06-30T00:00:00.000');
INSERT INTO dbo.acc_fiscal_year ([fiscal_year_id], [company_id], [code], [start_date], [end_date]) VALUES (2, 1, N'FY2026-27', '2026-07-01T00:00:00.000', '2027-06-30T00:00:00.000');
SET IDENTITY_INSERT dbo.acc_fiscal_year OFF;
GO

-- acc_legacy_ledger_map: 13 rows
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'04. Mock Staff 04 (Advance)', N'BT Staff Advance', 91, 2, 1, N'Pattern: <no>. <name> (Advance) -> 115001 + party');
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'04. Mock Staff 04 (Salary)', N'Bt Staff Salary', 56, 2, 1, N'Pattern: <no>. <name> (Salary) -> 520001 + party');
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'Bkash Charges', N'Bank Charges', 78, 1, NULL, NULL);
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'BT Bkash Collection', N'All Bkash', 82, 2, NULL, NULL);
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'BT Fare (Customer Home Delivery)', N'BT All Fare', 65, 2, NULL, NULL);
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'Car Purchase', N'Direct Expenses', 31, 1, NULL, N'Reclassified: expense -> fixed asset');
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'Coats Bangladesh Tender Collection', N'Tender Collection', 48, 1, 9, N'Mock party');
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'GEC Electric Bill', N'GEC Branch Expense', 60, 3, NULL, NULL);
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'GEC Nagad Collection', N'All Nagad', 83, 3, NULL, NULL);
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'HLS City POS Collection', N'POS City Bank', 85, 4, NULL, NULL);
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'HLS Shop Rent', N'HLS Branch Expense', 59, 4, NULL, NULL);
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'Main Boss Cash Withdrawal', N'Main Boss', 12, 1, 10, N'Reclassified: expense -> owner drawings');
INSERT INTO dbo.acc_legacy_ledger_map ([company_id], [tally_ledger_name], [tally_parent_group], [account_id], [branch_id], [party_id], [notes]) VALUES (1, N'Thread Purchase', N'Factory Accessories & Matarials', 53, 6, NULL, NULL);
GO

-- acc_party: 43 rows
SET IDENTITY_INSERT dbo.acc_party ON;
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (1, 1, N'EMPLOYEE', N'E-04', N'Mock Staff 04', 2, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (2, 1, N'EMPLOYEE', N'E-112', N'Mock Staff 112', 3, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (3, 1, N'EMPLOYEE', N'E-109', N'Mock Staff 109', 4, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (4, 1, N'EMPLOYEE', N'E-166', N'Mock Staff 166', 1, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (5, 1, N'WORKER', N'W-1002', N'Mock Worker 1002', 6, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (6, 1, N'WORKER', N'W-1006', N'Mock Worker 1006', 6, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (7, 1, N'SUPPLIER', N'S-001', N'Mock Fabric Supplier', 1, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (8, 1, N'SUPPLIER', N'S-002', N'Mock Embroidery Vendor', 6, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (9, 1, N'CUSTOMER', N'C-001', N'Mock Tender Client', 1, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (10, 1, N'OWNER', N'O-001', N'Mock Owner A', 1, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (11, 1, N'LENDER', N'L-001', N'Mock Bank CC Facility', 1, NULL, 1, '2026-09-24T19:36:18.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (18, 1, N'SUPPLIER', N'S-1', N'S-1 (auto)', 1, NULL, 1, '2026-10-01T16:39:06.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (19, 1, N'SUPPLIER', N'S-2', N'S-2 (auto)', 2, NULL, 1, '2026-10-12T15:03:04.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (20, 1, N'CUSTOMER', N'C-1', N'Mahabub Chowdhury', NULL, N'01744878564', 1, '2026-10-12T22:30:26.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (21, 1, N'CUSTOMER', N'C-2', N'Saimum', NULL, N'01744878564', 1, '2026-10-12T22:30:26.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (22, 1, N'EMPLOYEE', N'E-1001', N'System Admin', NULL, N'', 1, '2026-10-12T22:30:26.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (23, 1, N'EMPLOYEE', N'E-1002', N'Md Javed Hossain', NULL, N'', 1, '2026-10-12T22:30:26.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (24, 1, N'EMPLOYEE', N'E-1003', N'Javed Hossain', NULL, N'', 1, '2026-10-12T22:30:26.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (25, 1, N'SUPPLIER', N'S-BNF', N'BN FABRICS', NULL, NULL, 1, '2026-10-17T16:50:58.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (26, 1, N'CUSTOMER', N'C-3', N'Gypsy', NULL, N'01744878564', 1, '2026-10-17T17:32:22.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (27, 1, N'CUSTOMER', N'C-4', N'Mahabub Corporate', NULL, N'01968377904', 1, '2026-10-27T13:50:20.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (28, 1, N'EMPLOYEE', N'E-1004', N'Ananta Gosh', NULL, N'', 1, '2026-10-27T18:44:17.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (29, 1, N'CUSTOMER', N'C-5', N'TEST Mahabub', NULL, N'01744878564', 1, '2026-10-29T14:23:31.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (30, 1, N'CUSTOMER', N'C-6', N'Mr shihab uddin ', NULL, N'01863254033', 1, '2026-10-29T15:09:50.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (31, 1, N'CUSTOMER', N'C-7', N'Mr Toslim Uddin Younus', NULL, N'01307874541', 1, '2026-10-29T15:17:17.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (32, 1, N'EMPLOYEE', N'E-1005', N'Md Younus', NULL, N'', 1, '2026-10-31T12:02:49.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (33, 1, N'EMPLOYEE', N'E-1006', N'Md Mehedi Hossain', NULL, N'', 1, '2026-10-31T12:03:10.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (34, 1, N'EMPLOYEE', N'E-1007', N'Awal Hossain', NULL, N'', 1, '2026-10-31T15:52:41.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (35, 1, N'EMPLOYEE', N'E-TEST001', N'Test Branch User', NULL, NULL, 1, '2026-12-01T17:37:07.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (36, 1, N'CUSTOMER', N'C-8', N'Mahabub Alam', NULL, N'01744878564', 1, '2026-12-03T21:32:32.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (37, 1, N'CUSTOMER', N'C-9', N'E2E VIP Customer', NULL, N'01711000999', 1, '2026-12-03T22:53:41.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (38, 1, N'EMPLOYEE', N'E-1008', N'Abidur Rahman Saimum', NULL, N'', 1, '2026-12-04T09:36:44.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (39, 1, N'CUSTOMER', N'C-10', N'Corp Test', NULL, N'01744878564', 1, '2026-12-04T09:58:24.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (40, 1, N'CUSTOMER', N'C-11', N'Mahabub', NULL, N'01744878564', 1, '2026-12-05T23:03:53.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (41, 1, N'CUSTOMER', N'C-12', N'Test Corporate', NULL, N'01744878564', 1, '2026-12-05T23:06:00.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (42, 1, N'CUSTOMER', N'C-13', N'Ananto', NULL, N'01876225282', 1, '2026-12-07T16:19:55.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (43, 1, N'CUSTOMER', N'C-14', N'Ananto', NULL, N'01876225282', 1, '2026-12-07T16:20:08.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (44, 1, N'CUSTOMER', N'C-15', N'Mahabub Chowdhury', NULL, N'01744878564', 1, '2026-12-12T17:16:25.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (45, 1, N'CUSTOMER', N'C-16', N'Mahabub', NULL, N'01744878564', 1, '2026-12-15T12:36:33.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (46, 1, N'CUSTOMER', N'C-17', N'Corp. Test', NULL, N'01744878564', 1, '2026-12-16T14:33:03.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (47, 1, N'CUSTOMER', N'C-18', N'E2E VIP Customer', NULL, N'01711000999', 1, '2026-12-17T19:22:53.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (48, 1, N'CUSTOMER', N'C-19', N'Mahabub Chowdhury', NULL, N'01744878564', 1, '2026-12-21T12:01:45.000');
INSERT INTO dbo.acc_party ([party_id], [company_id], [party_type], [code], [name], [home_branch_id], [phone], [is_active], [created_at]) VALUES (49, 1, N'CUSTOMER', N'C-20', N'Coprorate Mahabub', NULL, N'01744878564', 1, '2026-12-23T09:08:55.000');
SET IDENTITY_INSERT dbo.acc_party OFF;
GO

-- acc_voucher_sequence: 14 rows
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 1, 2, 1, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 1, 2, 2, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 1, 2, 3, 1);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 2, 2, 2, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 3, 2, 1, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 3, 2, 2, 1);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 3, 2, 3, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 4, 2, 1, 4);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 4, 2, 2, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 4, 2, 3, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 5, 2, 1, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 5, 2, 2, 0);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 5, 2, 3, 24);
INSERT INTO dbo.acc_voucher_sequence ([company_id], [voucher_type_id], [fiscal_year_id], [branch_id], [last_no]) VALUES (1, 6, 2, 1, 1);
GO

-- acc_voucher_type: 6 rows
SET IDENTITY_INSERT dbo.acc_voucher_type ON;
INSERT INTO dbo.acc_voucher_type ([voucher_type_id], [code], [name]) VALUES (1, N'PMT', N'Payment');
INSERT INTO dbo.acc_voucher_type ([voucher_type_id], [code], [name]) VALUES (2, N'RCT', N'Receipt');
INSERT INTO dbo.acc_voucher_type ([voucher_type_id], [code], [name]) VALUES (3, N'JRN', N'Journal');
INSERT INTO dbo.acc_voucher_type ([voucher_type_id], [code], [name]) VALUES (4, N'CTR', N'Contra');
INSERT INTO dbo.acc_voucher_type ([voucher_type_id], [code], [name]) VALUES (5, N'SAL', N'Sales');
INSERT INTO dbo.acc_voucher_type ([voucher_type_id], [code], [name]) VALUES (6, N'PUR', N'Purchase');
SET IDENTITY_INSERT dbo.acc_voucher_type OFF;
GO

