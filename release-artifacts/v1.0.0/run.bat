@echo off
setlocal
cd /d "%~dp0"

echo ==============================================
echo   Ship Company System - quick start
echo ==============================================
echo.

if not defined ConnectionStrings__DefaultConnection (
    set "ConnectionStrings__DefaultConnection=Server=localhost\SQLEXPRESS;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True"
    echo Using default connection: localhost SQLEXPRESS, database ShipCompanyDb.
    echo Set ConnectionStrings__DefaultConnection before running to override.
    echo.
)

if exist "database\run_all.sql" (
    where sqlcmd >nul 2>nul
    if not errorlevel 1 (
        choice /c YN /n /m "Create or refresh the database with sqlcmd now? [Y/N] "
        if not errorlevel 2 sqlcmd -S localhost\SQLEXPRESS -E -i "database\run_all.sql"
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
echo Starting Ship Company System on http://localhost:5080 ...
echo Press Ctrl+C to stop the server.
echo.
start "" http://localhost:5080
ShipCompany.Web.exe
if errorlevel 1 goto :run_failed
exit /b 0

:partial
echo.
echo Admin setup needs username, password AND email together.
echo Leave all three empty to skip.
pause
exit /b 1

:run_failed
echo.
echo If the output above says a .NET runtime must be installed:
echo   download "ASP.NET Core Runtime 8.x - Windows x64" from
echo   https://dotnet.microsoft.com/download/dotnet/8.0
echo then run this file again.
pause
exit /b 1
