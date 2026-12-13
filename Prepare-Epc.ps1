param([Parameter(Mandatory=$true)][string]$Packages)
$ErrorActionPreference = 'Stop'
$source = (Resolve-Path $Packages).Path
$feed = Join-Path $PSScriptRoot '.feed'
New-Item -Type Directory -Force -Path $feed | Out-Null
foreach ($name in 'Core','Company','Identity','Dapper','Application','Domain','Logging','EntityFramework','Autofac') {
    $project = Join-Path $source "Epc.$name/Epc.$name.csproj"
    dotnet pack $project -o $feed -p:PackageVersion=1.2.7
    if ($LASTEXITCODE) { throw "Failed packing $project" }
}
dotnet restore (Join-Path $PSScriptRoot 'Verification/Checks.csproj') --source $feed --source https://api.nuget.org/v3/index.json
if ($LASTEXITCODE) { throw 'Restore failed' }
