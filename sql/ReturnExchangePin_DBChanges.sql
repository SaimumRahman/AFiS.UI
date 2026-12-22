-- ─────────────────────────────────────────────────────────────────────────────
-- PIN-verified Return/Exchange
--   * SaleReturnPin      one row per fully-paid invoice, PIN encrypted at rest
--   * SaleReturnPinAttempt  every verification / override / reprint attempt
--   * SaleReturnPinToken    short-lived single-use proof of a verification
-- Idempotent: safe to run more than once.
-- ─────────────────────────────────────────────────────────────────────────────
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID('dbo.SaleReturnPin', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaleReturnPin
    (
        SaleMasterId   INT            NOT NULL CONSTRAINT PK_SaleReturnPin PRIMARY KEY,
        PinCipher      NVARCHAR(MAX)  NOT NULL,
        GeneratedAt    DATETIME2      NOT NULL CONSTRAINT DF_SaleReturnPin_GeneratedAt DEFAULT (SYSDATETIME()),
        GeneratedBy    INT            NULL,
        FailedAttempts INT            NOT NULL CONSTRAINT DF_SaleReturnPin_FailedAttempts DEFAULT (0),
        LockedUntil    DATETIME2      NULL,
        LastAttemptAt  DATETIME2      NULL
    );
END;

IF OBJECT_ID('dbo.SaleReturnPinAttempt', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaleReturnPinAttempt
    (
        AttemptId    BIGINT        IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleReturnPinAttempt PRIMARY KEY,
        SaleMasterId INT           NULL,
        InvoiceNo    NVARCHAR(100) NOT NULL,
        UserId       INT           NOT NULL,
        StoreId      INT           NULL,
        CounterId    INT           NULL,
        Terminal     NVARCHAR(100) NULL,
        AttemptedAt  DATETIME2     NOT NULL CONSTRAINT DF_SaleReturnPinAttempt_At DEFAULT (SYSDATETIME()),
        Result       VARCHAR(20)   NOT NULL,
        Reason       NVARCHAR(200) NULL
    );
    CREATE INDEX IX_SaleReturnPinAttempt_Sale
        ON dbo.SaleReturnPinAttempt (SaleMasterId, AttemptedAt DESC);
END;

IF OBJECT_ID('dbo.SaleReturnPinToken', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaleReturnPinToken
    (
        TokenId      BIGINT       IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleReturnPinToken PRIMARY KEY,
        TokenHash    CHAR(64)     NOT NULL,
        SaleMasterId INT          NOT NULL,
        UserId       INT          NOT NULL,
        IssuedAt     DATETIME2    NOT NULL CONSTRAINT DF_SaleReturnPinToken_IssuedAt DEFAULT (SYSDATETIME()),
        ExpiresAt    DATETIME2    NOT NULL,
        UsedAt       DATETIME2    NULL,
        IsOverride   BIT          NOT NULL CONSTRAINT DF_SaleReturnPinToken_IsOverride DEFAULT (0),
        Reason       NVARCHAR(200) NULL
    );
    CREATE UNIQUE INDEX UX_SaleReturnPinToken_Hash ON dbo.SaleReturnPinToken (TokenHash);
END;

-- New action keys: approve a return without a PIN, and reprint a PIN.
IF NOT EXISTS (SELECT 1 FROM dbo.Actions WHERE ActionKey = 'OVERRIDE')
    INSERT INTO dbo.Actions (ActionKey, Description) VALUES ('OVERRIDE', 'Manager override for a missing/lost PIN');

IF NOT EXISTS (SELECT 1 FROM dbo.Actions WHERE ActionKey = 'REPRINT_PIN')
    INSERT INTO dbo.Actions (ActionKey, Description) VALUES ('REPRINT_PIN', 'Reprint an invoice with its Return/Exchange PIN');

COMMIT TRANSACTION;

-- Report
SELECT 'SaleReturnPin rows' AS Item, COUNT(*) AS Cnt FROM dbo.SaleReturnPin
UNION ALL SELECT 'SaleReturnPinAttempt rows', COUNT(*) FROM dbo.SaleReturnPinAttempt
UNION ALL SELECT 'SaleReturnPinToken rows', COUNT(*) FROM dbo.SaleReturnPinToken
UNION ALL SELECT 'Actions', COUNT(*) FROM dbo.Actions WHERE ActionKey IN ('OVERRIDE','REPRINT_PIN');
