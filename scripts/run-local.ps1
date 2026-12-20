$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$server = $env:SHIPCOMPANY_SQL_SERVER
if ([string]::IsNullOrWhiteSpace($server)) { $server = 'localhost' }
$server = $server.Trim()
$localServerPattern = '^(?:\.|\(local\)|localhost|127\.0\.0\.1)(?:\\[^\\,]+|,\d+)?$|^\(localdb\)\\[^\\]+$'
if (-not [string]::IsNullOrWhiteSpace($env:COMPUTERNAME)) {
    $localServerPattern += '|^' + [regex]::Escape($env:COMPUTERNAME) + '(?:\\[^\\,]+|,\d+)?$'
}
if ($server -notmatch $localServerPattern) { throw 'This local development helper only accepts a local SQL Server instance.' }
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'The .NET SDK is required to run the local development app.' }

$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:SHIPCOMPANY_SQL_SERVER = $server
$env:ConnectionStrings__DefaultConnection = "Server=$server;Database=ShipCompany;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
Write-Host 'LOCAL DEVELOPMENT HELPER: using the local ShipCompany database and Development-only bootstrap settings.'
Push-Location $root
$runExitCode = 0
try {
    & dotnet run --project 'src/ShipCompany.Web/ShipCompany.Web.csproj' --launch-profile 'ShipCompany.Web'
    $runExitCode = $LASTEXITCODE
}
finally {
    Pop-Location
}
if ($runExitCode -ne 0) { throw "The local web app exited with code $runExitCode." }
