-- Create user datebase
IF NOT EXISTS(SELECT name FROM [{dataBaseName}].sys.sql_logins WHERE name = '{dataBaseUserName}')
BEGIN
    CREATE LOGIN [{dataBaseUserName}] WITH PASSWORD = '{dataBaseUserName}', CHECK_EXPIRATION=OFF, CHECK_POLICY=OFF, DEFAULT_DATABASE = [{dataBaseName}]	
END
GO

CREATE USER [{dataBaseUserName}] FOR LOGIN [{dataBaseUserName}] WITH DEFAULT_SCHEMA=[dbo]

exec [{dataBaseName}].dbo.sp_addrolemember db_datareader, '{dataBaseUserName}'
exec [{dataBaseName}].dbo.sp_addrolemember db_datawriter, '{dataBaseUserName}'
--exec [{dataBaseName}].dbo.sp_addrolemember db_ddladmin, '{dataBaseUserName}'