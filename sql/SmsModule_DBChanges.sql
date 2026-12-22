-- SMS module schema required by SmsSettingsRepo / SmsLogRepo.
-- Idempotent. Does not contain provider credentials or send messages.
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID('dbo.SmsSettings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SmsSettings (
        Id           INT NOT NULL CONSTRAINT PK_SmsSettings PRIMARY KEY,
        UserName     NVARCHAR(200) NOT NULL CONSTRAINT DF_SmsSettings_UserName DEFAULT (N''),
        Password     NVARCHAR(500) NOT NULL CONSTRAINT DF_SmsSettings_Password DEFAULT (N''),
        Sid          NVARCHAR(200) NOT NULL CONSTRAINT DF_SmsSettings_Sid DEFAULT (N''),
        ApiToken     NVARCHAR(1000) NOT NULL CONSTRAINT DF_SmsSettings_ApiToken DEFAULT (N''),
        ApiLink      NVARCHAR(1000) NOT NULL CONSTRAINT DF_SmsSettings_ApiLink DEFAULT (N''),
        IsActive     BIT NOT NULL CONSTRAINT DF_SmsSettings_IsActive DEFAULT (0),
        ModifiedBy   INT NULL,
        ModifiedDate DATETIME NULL,
        CONSTRAINT CK_SmsSettings_Id CHECK (Id = 1)
    );
END
GO

IF OBJECT_ID('dbo.SmsTemplates', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SmsTemplates (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SmsTemplates PRIMARY KEY,
        TemplateCode  NVARCHAR(100) NOT NULL,
        TemplateName  NVARCHAR(200) NOT NULL,
        IsEnabled     BIT NOT NULL CONSTRAINT DF_SmsTemplates_IsEnabled DEFAULT (1),
        TemplateText  NVARCHAR(MAX) NOT NULL CONSTRAINT DF_SmsTemplates_TemplateText DEFAULT (N''),
        DefaultText   NVARCHAR(MAX) NOT NULL CONSTRAINT DF_SmsTemplates_DefaultText DEFAULT (N''),
        AvailableTags NVARCHAR(MAX) NULL,
        ModifiedBy    INT NULL,
        ModifiedDate  DATETIME NULL,
        CONSTRAINT UQ_SmsTemplates_TemplateCode UNIQUE (TemplateCode)
    );
END
GO

IF OBJECT_ID('dbo.SmsLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SmsLog (
        Id             BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SmsLog PRIMARY KEY,
        SentDate       DATETIME NOT NULL CONSTRAINT DF_SmsLog_SentDate DEFAULT (GETDATE()),
        MobileNo       NVARCHAR(50) NOT NULL,
        ReferenceNo    NVARCHAR(200) NULL,
        StoreId        INT NULL,
        BranchName     NVARCHAR(200) NULL,
        SmsType        NVARCHAR(100) NULL,
        MessageBody    NVARCHAR(MAX) NULL,
        Status         NVARCHAR(50) NOT NULL CONSTRAINT DF_SmsLog_Status DEFAULT (N''),
        ErrorDetails   NVARCHAR(MAX) NULL,
        HttpStatusCode INT NULL,
        SentBy         INT NULL,
        SentByName     NVARCHAR(200) NULL
    );

    CREATE INDEX IX_SmsLog_SentDate ON dbo.SmsLog (SentDate DESC);
    CREATE INDEX IX_SmsLog_Store_SentDate ON dbo.SmsLog (StoreId, SentDate DESC);
    CREATE INDEX IX_SmsLog_Mobile ON dbo.SmsLog (MobileNo);
END
GO

-- Audit trigger for SMS settings, masking secrets. Created only when absent.
IF OBJECT_ID('dbo.trg_Audit_SmsSettings', 'TR') IS NULL
BEGIN
    EXEC(N'
    CREATE TRIGGER dbo.trg_Audit_SmsSettings ON dbo.SmsSettings
    AFTER INSERT, UPDATE, DELETE
    AS
    BEGIN
        SET NOCOUNT ON;
        INSERT dbo.AuditLog (TableName, Op, RowId, BusinessKey, OldData, NewData, ChangedBy, AppUser, HostName)
        SELECT N''SmsSettings'',
               CASE WHEN d.Id IS NULL THEN ''I'' WHEN i.Id IS NULL THEN ''D'' ELSE ''U'' END,
               COALESCE(i.Id, d.Id),
               N''SmsSettings'',
               (SELECT d2.Id, d2.UserName, d2.Sid,
                       Password = REPLICATE(''*'', LEN(d2.Password)),
                       ApiToken = REPLICATE(''*'', LEN(d2.ApiToken))
                FROM deleted d2 WHERE d2.Id = d.Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               (SELECT i2.Id, i2.UserName, i2.Sid,
                       Password = REPLICATE(''*'', LEN(i2.Password)),
                       ApiToken = REPLICATE(''*'', LEN(i2.ApiToken))
                FROM inserted i2 WHERE i2.Id = i.Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               NULL, SUSER_SNAME(), HOST_NAME()
        FROM inserted i FULL OUTER JOIN deleted d ON d.Id = i.Id;
    END');
END
GO

PRINT 'SmsModule_DBChanges.sql complete.';
GO
