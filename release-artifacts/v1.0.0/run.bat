@echo off
setlocal
cd /d "%~dp0"

if not exist "ShipCompany.Web.exe" (
    echo ==============================================
    echo   Wrong folder - the app files are not here
    echo ==============================================
    echo.
    echo This launcher must run from inside the extracted release package.
    echo.
    echo 1. Download ShipCompany-Release-win-x64.zip from the release page
    echo 2. Extract that zip
    echo 3. Open the extracted ShipCompany-win-x64 folder
    echo 4. Double-click run.bat there
    echo.
    pause
    exit /b 1
)

echo ==============================================
echo   Ship Company System - quick start
echo ==============================================
echo.

if not defined ConnectionStrings__DefaultConnection goto :ask_connection
goto :connection_ready

:ask_connection
set /p "SQLINSTANCE=SQL Server instance [ENTER = auto-detect, or type localhost or localhost\SQLEXPRESS]: "
if defined SQLINSTANCE (
    set "ConnectionStrings__DefaultConnection=Server=%SQLINSTANCE%;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True"
    echo Using connection: %SQLINSTANCE% -^> database ShipCompanyDb.
) else (
    echo Auto-detecting SQL Server - the app will find it by itself.
)
echo.

:connection_ready
if not defined SQLINSTANCE set "SQLINSTANCE=localhost"

if exist "database\run_all.sql" (
    where sqlcmd >nul 2>nul
    if not errorlevel 1 (
        choice /c YN /n /m "Create or refresh the database with sqlcmd now? [Y/N] "
        if not errorlevel 2 (
            sqlcmd -S %SQLINSTANCE% -E -Q "IF DB_ID('ShipCompanyDb') IS NULL CREATE DATABASE ShipCompanyDb;"
            pushd database
            sqlcmd -S %SQLINSTANCE% -E -d ShipCompanyDb -i run_all.sql
            popd
        )
    )
)

echo First-run admin setup. Press Enter on all three to skip.
if not defined INITIAL_ADMIN_USERNAME set /p "INITIAL_ADMIN_USERNAME=Admin username: "
if not defined INITIAL_ADMIN_PASSWORD set /p "INITIAL_ADMIN_PASSWORD=Admin password: "
if not defined INITIAL_ADMIN_EMAIL set /p "INITIAL_ADMIN_EMAIL=Admin email: "

if defined INITIAL_ADMIN_USERNAME if not defined INITIAL_ADMIN_PASSWORD goto :partial
if defined INITIAL_ADMIN_USERNAME if not defined INITIAL_ADMIN_EMAIL goto :partial
if defined INITIAL_ADMIN_PASSWORD if not defined INITIAL_ADMIN_USERNAME goto :partial
if defined INITIAL_ADMIN_PASSWORD if not defined INITIAL_ADMIN_EMAIL goto :partial
if defined INITIAL_ADMIN_EMAIL if not defined INITIAL_ADMIN_USERNAME goto :partial
if defined INITIAL_ADMIN_EMAIL if not defined INITIAL_ADMIN_PASSWORD goto :partial

set "ASPNETCORE_URLS=http://localhost:5080"
echo.
echo Starting the server in its own window...
start "Ship Company System - server (close this window to stop)" cmd /k ShipCompany.Web.exe

echo Waiting for the server to answer on http://localhost:5080 ...
powershell -NoProfile -Command "for($i=0;$i -lt 90;$i++){ try { $r = Invoke-WebRequest -UseBasicParsing -Uri http://localhost:5080 -TimeoutSec 2; if ($r.StatusCode -eq 200) { exit 0 } } catch {}; Start-Sleep -Milliseconds 500 }; exit 1"
if errorlevel 1 goto :server_not_up

start "" http://localhost:5080
echo.
echo Server is running and the browser is open.
echo Close the "Ship Company System - server" window to stop the server.
timeout /t 5 >nul
exit /b 0

:partial
echo.
echo Admin setup needs username, password AND email together.
echo Leave all three empty to skip.
pause
exit /b 1

:server_not_up
echo.
echo The server did not respond in time.
echo Look at the "Ship Company System - server" window for the error:
echo   - "You must install .NET" means install the ASP.NET Core Runtime 8.x
echo     (Windows x64) from https://dotnet.microsoft.com/download/dotnet/8.0
echo   - any red error text - share that text for help.
pause
exit /b 1
