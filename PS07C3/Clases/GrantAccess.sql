-- Grant login and user access for Windows account to the PS07C3 database
-- Run this in SQL Server Management Studio as an administrator (e.g., using sa or a sysadmin account)

-- Replace DOMAIN\User with your machine account if different (current failing account: DESKTOP-4C7J89I\Administrador)
USE master;
GO

-- Create login for Windows user if it does not exist
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = N'DESKTOP-4C7J89I\Administrador')
BEGIN
	CREATE LOGIN [DESKTOP-4C7J89I\Administrador] FROM WINDOWS;
END
GO

-- Create user in PS07C3 database and map to the login
USE PS07C3;
GO
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'DESKTOP-4C7J89I\Administrador')
BEGIN
	CREATE USER [DESKTOP-4C7J89I\Administrador] FOR LOGIN [DESKTOP-4C7J89I\Administrador];
END
GO

-- Grant common roles (adjust as needed)
ALTER ROLE [db_owner] ADD MEMBER [DESKTOP-4C7J89I\Administrador];
-- Alternatively for less privileges use:
-- ALTER ROLE [db_datareader] ADD MEMBER [DESKTOP-4C7J89I\Administrador];
-- ALTER ROLE [db_datawriter] ADD MEMBER [DESKTOP-4C7J89I\Administrador];
GO

-- If default database for the login causes failures, set it to master or PS07C3
ALTER LOGIN [DESKTOP-4C7J89I\Administrador] WITH DEFAULT_DATABASE = PS07C3;
GO

PRINT 'Done: Login and user ensured, roles assigned.';
