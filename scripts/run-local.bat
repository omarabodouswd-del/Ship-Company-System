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
    echo This local development helper only accepts a local SQL Server instance.
    exit /b 1
)
where dotnet >nul 2>nul
if errorlevel 1 (
    echo The .NET SDK is required to run the local development app.
    exit /b 1
)
set "ASPNETCORE_ENVIRONMENT=Development"
set "SHIPCOMPANY_SQL_SERVER=%SERVER%"
set "ConnectionStrings__DefaultConnection=Server=%SERVER%;Database=ShipCompany;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
echo LOCAL DEVELOPMENT HELPER: using the local ShipCompany database and Development-only bootstrap settings.
for %%I in ("%~dp0..") do set "ROOT=%%~fI"
pushd "%ROOT%"
dotnet run --project "%ROOT%\src\ShipCompany.Web\ShipCompany.Web.csproj" --launch-profile "ShipCompany.Web"
set "RUN_EXIT=%ERRORLEVEL%"
popd
endlocal & exit /b %RUN_EXIT%
