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

taskkill /IM ShipCompany.Web.exe /F >nul 2>nul

cls
echo ==============================================
echo   Ship Company System - quick start
echo ==============================================
echo.
echo The app finds SQL Server and creates the database by itself.
echo.
echo Optional - to force a specific SQL Server instance, close this
echo window, open PowerShell in this folder and run:
echo   $env:ConnectionStrings__DefaultConnection="Server=YOUR_SERVER;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True"
echo   .\run.bat
echo.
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

if not defined ConnectionStrings__DefaultConnection set "ConnectionStrings__DefaultConnection=Server=localhost;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True"

set "ASPNETCORE_URLS=http://localhost:5080"
echo.
echo Starting the server in its own window...
start "Ship Company System - SERVER (keep this open)" cmd /k ShipCompany.Web.exe

echo Waiting for the server to answer on http://localhost:5080 ...
powershell -NoProfile -Command "for($i=0;$i -lt 90;$i++){ try { $r = Invoke-WebRequest -UseBasicParsing -Uri http://localhost:5080 -TimeoutSec 2; if ($r.StatusCode -eq 200) { exit 0 } } catch {}; Start-Sleep -Milliseconds 500 }; exit 1"
if errorlevel 1 goto :server_not_up

start "" http://localhost:5080
echo.
echo The site is running in your browser.
echo KEEP the "Ship Company System - SERVER" window open while you use the site.
echo Its lines show exactly what the app did with the database.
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
echo Look at the "Ship Company System - SERVER" window for the error:
echo   - "You must install .NET" means install the ASP.NET Core Runtime 8.x
echo     (Windows x64) from https://dotnet.microsoft.com/download/dotnet/8.0
echo   - any red error text - share that text for help.
pause
exit /b 1
