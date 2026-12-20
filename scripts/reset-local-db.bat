@echo off
setlocal
set "SERVER=%SHIPCOMPANY_SQL_SERVER%"
if not defined SERVER set "SERVER=localhost"
set "LOCAL_SERVER_OK="
if /I "%SERVER%"=="." set "LOCAL_SERVER_OK=1"
if /I "%SERVER%"=="(local)" set "LOCAL_SERVER_OK=1"
if /I "%SERVER%"=="localhost" set "LOCAL_SERVER_OK=1"
if /I "%SERVER%"=="127.0.0.1" set "LOCAL_SERVER_OK=1"
if /I "%SERVER%"=="%COMPUTERNAME%" set "LOCAL_SERVER_OK=1"
if /I "%SERVER%"=="(localdb)\MSSQLLocalDB" set "LOCAL_SERVER_OK=1"
if /I "%SERVER:~0,10%"=="localhost\" set "LOCAL_SERVER_OK=1"
if /I "%SERVER:~0,10%"=="localhost," set "LOCAL_SERVER_OK=1"
if /I "%SERVER:~0,10%"=="127.0.0.1\" set "LOCAL_SERVER_OK=1"
if /I "%SERVER:~0,10%"=="127.0.0.1," set "LOCAL_SERVER_OK=1"
if /I "%SERVER:~0,10%"=="(localdb)\" set "LOCAL_SERVER_OK=1"
if /I "%SERVER:~0,2%"==".\" set "LOCAL_SERVER_OK=1"
if not defined LOCAL_SERVER_OK (
    echo Refusing to drop ShipCompany on a non-local SQL Server.
    exit /b 1
)
where sqlcmd >nul 2>nul
if errorlevel 1 (
    echo sqlcmd is required to reset the local database.
    exit /b 1
)
echo LOCAL DEVELOPMENT HELPER: this permanently drops and recreates the local ShipCompany database.
for %%I in ("%~dp0..") do set "ROOT=%%~fI"
sqlcmd -S "%SERVER%" -d master -E -b -f 65001 -Q "IF DB_ID(N'ShipCompany') IS NOT NULL BEGIN ALTER DATABASE [ShipCompany] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [ShipCompany]; END;"
if errorlevel 1 exit /b 1
for %%F in (01_schema.sql 03_queries.sql 04_views.sql 05_procedures.sql 06_triggers.sql 07_indexes.sql) do (
    echo Applying %%F
    if /I "%%F"=="01_schema.sql" (
        sqlcmd -S "%SERVER%" -d master -E -b -f 65001 -i "%ROOT%\database\%%F"
    ) else (
        sqlcmd -S "%SERVER%" -d ShipCompany -E -b -f 65001 -i "%ROOT%\database\%%F"
    )
    if errorlevel 1 exit /b 1
)
echo Local schema reset complete.
echo Next: start the app once to provision the local first Admin, stop it, run scripts\seed-local-db.bat, then start the app again.
endlocal
