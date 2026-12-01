-- =========================================================================
-- LegacyUserId1_AdminGroup_DBChanges.sql
--
-- Adds UserId 1 (cubictech@gmail.com) to the Admin system group (4016)
-- so that its access no longer depends on the hardcoded UserId == 1 bypass
-- that is removed in Phase 4 (Routes.razor / PanelMenu.razor).
--
-- Idempotent / safe to re-run.   Target: AFiSDb
-- =========================================================================
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.UserGroups WHERE UserId = 1 AND GroupId = 4016)
BEGIN
    INSERT dbo.UserGroups (UserId, GroupId) VALUES (1, 4016);
END
GO

-- Verification
SELECT ug.UserId, gr.GroupName, gr.IsSystem
FROM dbo.UserGroups ug
JOIN dbo.GroupsRole gr ON gr.GroupId = ug.GroupId
WHERE ug.UserId = 1;
GO