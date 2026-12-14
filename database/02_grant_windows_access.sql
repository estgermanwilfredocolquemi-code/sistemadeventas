-- Ejecútalo en SSMS conectado a la instancia correcta usando una cuenta administradora de SQL Server.
-- Cambia el valor por el inicio de sesión de Windows que aparece en el error de la aplicación.
USE [master];
GO

DECLARE @DatabaseName sysname = N'NexCodeSales';
DECLARE @WindowsLogin sysname = N'DOMINIO\Usuario';

IF DB_ID(@DatabaseName) IS NULL
    THROW 50001, 'No existe NexCodeSales. Ejecuta primero 01_create_database.sql.', 1;

IF SUSER_ID(@WindowsLogin) IS NULL
BEGIN
    DECLARE @CreateLogin nvarchar(max) = N'CREATE LOGIN ' + QUOTENAME(@WindowsLogin) + N' FROM WINDOWS;';
    EXEC sys.sp_executesql @CreateLogin;
END;

DECLARE @GrantAccess nvarchar(max) =
    N'USE ' + QUOTENAME(@DatabaseName) + N';'
  + N' IF DATABASE_PRINCIPAL_ID(' + QUOTENAME(@WindowsLogin, '''') + N') IS NULL'
  + N' CREATE USER ' + QUOTENAME(@WindowsLogin) + N' FOR LOGIN ' + QUOTENAME(@WindowsLogin) + N';'
  + N' IF NOT EXISTS (SELECT 1 FROM sys.database_role_members rm JOIN sys.database_principals r ON r.principal_id = rm.role_principal_id JOIN sys.database_principals u ON u.principal_id = rm.member_principal_id WHERE r.name = N''db_datareader'' AND u.name = ' + QUOTENAME(@WindowsLogin, '''') + N') ALTER ROLE [db_datareader] ADD MEMBER ' + QUOTENAME(@WindowsLogin) + N';'
  + N' IF NOT EXISTS (SELECT 1 FROM sys.database_role_members rm JOIN sys.database_principals r ON r.principal_id = rm.role_principal_id JOIN sys.database_principals u ON u.principal_id = rm.member_principal_id WHERE r.name = N''db_datawriter'' AND u.name = ' + QUOTENAME(@WindowsLogin, '''') + N') ALTER ROLE [db_datawriter] ADD MEMBER ' + QUOTENAME(@WindowsLogin) + N';';

EXEC sys.sp_executesql @GrantAccess;
PRINT N'Acceso de lectura y escritura concedido a ' + @WindowsLogin + N' en NexCodeSales.';
