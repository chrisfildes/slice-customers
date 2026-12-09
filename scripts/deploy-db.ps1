# Builds the database project and publishes the dacpac with SqlPackage.
#
#   ./scripts/deploy-db.ps1                      # the docker compose SQL Server, with the password from .env
#   ./scripts/deploy-db.ps1 -Profile <file.xml>  # any other publish profile (it must hold its own target)
#
# Requires: .NET SDK, and for the local target `docker compose up -d` and scripts/init-local.ps1.
param(
    [string]$Profile
)

$ErrorActionPreference = 'Stop'

$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$project = Join-Path $root 'database\SliceCustomers\SliceCustomers.sqlproj'
$dacpac = Join-Path $root 'database\SliceCustomers\bin\Release\SliceCustomers.dacpac'

Push-Location $root
try {
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'dotnet tool restore failed' }

    dotnet build $project -c Release
    if ($LASTEXITCODE -ne 0) { throw 'Database project build failed' }

    if ($Profile) {
        dotnet sqlpackage /Action:Publish /SourceFile:$dacpac /Profile:$Profile
    }
    else {
        if (-not (Test-Path .env)) { throw '.env is missing. Run scripts/init-local.ps1 first.' }
        $settings = @{}
        foreach ($line in Get-Content .env) {
            if ($line -match '^([A-Za-z_][A-Za-z0-9_]*)=(.*)$') { $settings[$Matches[1]] = $Matches[2] }
        }
        $port = if ($settings['SQL_PORT']) { $settings['SQL_PORT'] } else { '1433' }
        $connection = "Data Source=localhost,$port;Initial Catalog=SliceCustomers;User ID=sa;Password=$($settings['MSSQL_SA_PASSWORD']);Encrypt=True;Trust Server Certificate=True;Connect Timeout=60"
        $localProfile = Join-Path $root 'database\SliceCustomers\Publish\local.publish.xml'
        dotnet sqlpackage /Action:Publish /SourceFile:$dacpac /Profile:$localProfile /TargetConnectionString:$connection
    }
    if ($LASTEXITCODE -ne 0) { throw 'SqlPackage publish failed' }
}
finally {
    Pop-Location
}
