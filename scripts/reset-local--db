$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$server = $env:SHIPCOMPANY_SQL_SERVER
if ([string]::IsNullOrWhiteSpace($server)) { $server = 'localhost' }
$server = $server.Trim()
$localServerPattern = '^(?:\.|\(local\)|localhost|127\.0\.0\.1)(?:\\[^\\,]+|,\d+)?$|^\(localdb\)\\[^\\]+$'
if (-not [string]::IsNullOrWhiteSpace($env:COMPUTERNAME)) {
    $localServerPattern += '|^' + [regex]::Escape($env:COMPUTERNAME) + '(?:\\[^\\,]+|,\d+)?$'
}
if ($server -notmatch $localServerPattern) { throw 'Refusing to drop ShipCompany on a non-local SQL Server.' }
if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw 'sqlcmd is required to reset the local database.' }

Write-Host 'LOCAL DEVELOPMENT HELPER: this permanently drops and recreates the local ShipCompany database.'
$dropDatabase = "IF DB_ID(N'ShipCompany') IS NOT NULL BEGIN ALTER DATABASE [ShipCompany] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [ShipCompany]; END;"
& sqlcmd -S $server -d master -E -b -f 65001 -Q $dropDatabase
if ($LASTEXITCODE -ne 0) { throw 'sqlcmd failed while dropping the local database.' }

$databaseRoot = Join-Path $root 'database'
$schemaFiles = @('01_schema.sql', '03_queries.sql', '04_views.sql', '05_procedures.sql', '06_triggers.sql', '07_indexes.sql')
foreach ($file in $schemaFiles) {
    $targetDatabase = if ($file -eq '01_schema.sql') { 'master' } else { 'ShipCompany' }
    $filePath = Join-Path $databaseRoot $file
    Write-Host "Applying $file"
    & sqlcmd -S $server -d $targetDatabase -E -b -f 65001 -i $filePath
    if ($LASTEXITCODE -ne 0) { throw "sqlcmd failed while applying $file." }
}

Write-Host 'Local schema reset complete.'
Write-Host 'Next: start the app once to provision the local first Admin, stop it, run scripts/seed-local-db.ps1, then start the app again.'
