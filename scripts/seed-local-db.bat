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
    echo Refusing to seed a non-local SQL Server.
    exit /b 1
)
where sqlcmd >nul 2>nul
if errorlevel 1 (
    echo sqlcmd is required to seed the local database.
    exit /b 1
)
echo LOCAL DEVELOPMENT HELPER: loading sample records into ShipCompany using UTF-8.
for %%I in ("%~dp0..") do set "ROOT=%%~fI"
sqlcmd -S "%SERVER%" -d ShipCompany -E -b -f 65001 -i "%ROOT%\database\02_seed.sql"
if errorlevel 1 (
    echo sqlcmd failed. Start the app once before seeding so the first Admin is provisioned.
    exit /b 1
)
echo Local sample data loaded. Start the app with the Development launch profile.
endlocal
