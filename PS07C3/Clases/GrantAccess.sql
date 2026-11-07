-- Run this in SQL Server Management Studio connected to:
-- DESKTOP-4C7J89I\SQLEXPRESS
-- Execute as a sysadmin or another account with permission to grant access.

USE master;
GO

IF DB_ID(N'PS07C3') IS NULL
BEGIN
	THROW 50000, 'Database PS07C3 does not exist on this SQL Server instance.', 1;
END
GO

IF EXISTS (SELECT 1 FROM sys.databases WHERE name = N'PS07C3' AND state_desc <> N'ONLINE')
BEGIN
	THROW 50001, 'Database PS07C3 is not online.', 1;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'DESKTOP-4C7J89I\Administrador')
BEGIN
	CREATE LOGIN [DESKTOP-4C7J89I\Administrador] FROM WINDOWS;
END
GO

ALTER LOGIN [DESKTOP-4C7J89I\Administrador] WITH DEFAULT_DATABASE = [PS07C3];
GO

USE PS07C3;
GO

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'DESKTOP-4C7J89I\Administrador')
BEGIN
	CREATE USER [DESKTOP-4C7J89I\Administrador] FOR LOGIN [DESKTOP-4C7J89I\Administrador];
END
GO

-- Repair an orphaned user if the database was restored or copied.
ALTER USER [DESKTOP-4C7J89I\Administrador]
WITH LOGIN = [DESKTOP-4C7J89I\Administrador];
GO

IF NOT EXISTS
(
	SELECT 1
	FROM sys.database_role_members drm
	JOIN sys.database_principals role_principal ON role_principal.principal_id = drm.role_principal_id
	JOIN sys.database_principals user_principal ON user_principal.principal_id = drm.member_principal_id
	WHERE role_principal.name = N'db_datareader'
	  AND user_principal.name = N'DESKTOP-4C7J89I\Administrador'
)
	ALTER ROLE [db_datareader] ADD MEMBER [DESKTOP-4C7J89I\Administrador];

IF NOT EXISTS
(
	SELECT 1
	FROM sys.database_role_members drm
	JOIN sys.database_principals role_principal ON role_principal.principal_id = drm.role_principal_id
	JOIN sys.database_principals user_principal ON user_principal.principal_id = drm.member_principal_id
	WHERE role_principal.name = N'db_datawriter'
	  AND user_principal.name = N'DESKTOP-4C7J89I\Administrador'
)
	ALTER ROLE [db_datawriter] ADD MEMBER [DESKTOP-4C7J89I\Administrador];
GO

PRINT 'Done: Windows account can access PS07C3.';
