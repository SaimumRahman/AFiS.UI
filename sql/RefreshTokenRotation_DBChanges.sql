-- =========================================================================
-- RefreshTokenRotation_DBChanges.sql
-- T2.2: refresh token rotation, hashing, revocation.
-- Idempotent. Target: AFiSDb
-- =========================================================================
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF COL_LENGTH('dbo.core_RefreshToken', 'ExpiresAt') IS NULL
    ALTER TABLE dbo.core_RefreshToken ADD ExpiresAt DATETIME NULL;
GO
IF COL_LENGTH('dbo.core_RefreshToken', 'RevokedAt') IS NULL
    ALTER TABLE dbo.core_RefreshToken ADD RevokedAt DATETIME NULL;
GO
IF COL_LENGTH('dbo.core_RefreshToken', 'ReplacedBy') IS NULL
    ALTER TABLE dbo.core_RefreshToken ADD ReplacedBy NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.core_RefreshToken', 'CreatedAt') IS NULL
    ALTER TABLE dbo.core_RefreshToken ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_core_RefreshToken_CreatedAt DEFAULT GETDATE();
GO

-- Backfill ExpiresAt for existing rows (91 days from CreatedAt approx).
UPDATE dbo.core_RefreshToken SET ExpiresAt = DATEADD(day, 91, CreatedAt) WHERE ExpiresAt IS NULL;
GO