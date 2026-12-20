$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$server = $env:SHIPCOMPANY_SQL_SERVER
if ([string]::IsNullOrWhiteSpace($server)) { $server = 'localhost' }
$server = $server.Trim()
$localServerPattern = '^(?:\.|\(local\)|localhost|127\.0\.0\.1)(?:\\[^\\,]+|,\d+)?$|^\(localdb\)\\[^\\]+$'
if (-not [string]::IsNullOrWhiteSpace($env:COMPUTERNAME)) {
    $localServerPattern += '|^' + [regex]::Escape($env:COMPUTERNAME) + '(?:\\[^\\,]+|,\d+)?$'
}
if ($server -notmatch $localServerPattern) { throw 'Refusing to seed a non-local SQL Server.' }
if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw 'sqlcmd is required to seed the local database.' }

Write-Host 'LOCAL DEVELOPMENT HELPER: loading sample records into ShipCompany using UTF-8.'
$seedFile = Join-Path (Join-Path $root 'database') '02_seed.sql'
& sqlcmd -S $server -d ShipCompany -E -b -f 65001 -i $seedFile
if ($LASTEXITCODE -ne 0) { throw 'sqlcmd failed while loading the local seed data. Provision the first Admin by starting the app once before seeding.' }
Write-Host 'Local sample data loaded. Start the app with the Development launch profile.'
