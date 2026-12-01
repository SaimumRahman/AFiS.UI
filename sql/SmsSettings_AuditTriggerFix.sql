-- Repair the SMS settings audit trigger's captured QUOTED_IDENTIFIER setting.
-- ALTER TRIGGER recompiles the definition with the required SET options; audit stays enabled.
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

ALTER TRIGGER dbo.trg_Audit_SmsSettings ON dbo.SmsSettings
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.AuditLog (TableName, Op, RowId, BusinessKey, OldData, NewData, ChangedBy, AppUser, HostName)
    SELECT N'SmsSettings',
           CASE WHEN d.Id IS NULL THEN 'I' WHEN i.Id IS NULL THEN 'D' ELSE 'U' END,
           COALESCE(i.Id, d.Id),
           N'SmsSettings',
           (SELECT d2.Id, d2.UserName, d2.Sid,
                   Password = REPLICATE('*', LEN(d2.Password)),
                   ApiToken = REPLICATE('*', LEN(d2.ApiToken))
            FROM deleted d2 WHERE d2.Id = d.Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
           (SELECT i2.Id, i2.UserName, i2.Sid,
                   Password = REPLICATE('*', LEN(i2.Password)),
                   ApiToken = REPLICATE('*', LEN(i2.ApiToken))
            FROM inserted i2 WHERE i2.Id = i.Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
           NULL, SUSER_SNAME(), HOST_NAME()
    FROM inserted i FULL OUTER JOIN deleted d ON d.Id = i.Id;
END
GO

PRINT 'SmsSettings_AuditTriggerFix.sql complete.';
GO
