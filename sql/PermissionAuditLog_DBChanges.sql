-- T7.3: Audit log for permission changes (group route permissions).
IF OBJECT_ID('dbo.PermissionAuditLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PermissionAuditLog
    (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        GroupId       INT NOT NULL,
        RouteId       INT NULL,
        Action        NVARCHAR(20) NOT NULL,   -- GRANT / REVOKE / BULK
        Actor         NVARCHAR(100) NOT NULL,
        CreatedAt     DATETIME NOT NULL DEFAULT GETDATE()
    );
    CREATE INDEX IX_PermissionAuditLog_GroupId ON dbo.PermissionAuditLog(GroupId);
    CREATE INDEX IX_PermissionAuditLog_CreatedAt ON dbo.PermissionAuditLog(CreatedAt);
END
GO