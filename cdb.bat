@ECHO OFF
if "%1" == "" goto error
if "%2" == "" goto error
if "%3" == "" goto error
if "%4" == "" goto error

sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\D04-SchemaMailing.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\D03-SchemaDocument.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\D02-SchemaCMS.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\D01-SchemaNetwork.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\C01-SchemaNetwork.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\C02-SchemaCMS.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\C03-SchemaDocument.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\C04-SchemaMailing.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\B01-loadBasicCoreData.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\B10-loadBasicCMSData.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\B20-loadBasicDocumentData.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\B30-loadBasicMailingData.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\E01-loadDataWithExamples.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\E10-loadCMSData.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\E20-loadDocumentData.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\E30-loadMailingData.sql"
sqlcmd -S %1 -U %3 -P %4 -d %2 -i "scripts\E99-loadDataTest.sql"
goto end
:error
echo Error en la llamada, usar cdb server database user pass
:end
echo Fin