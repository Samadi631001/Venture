[CmdletBinding()]
param(
    [ValidateSet('scan','suggest','check','apply','self-test')]
    [string]$Mode = 'check',
    [string]$Mapping = (Join-Path $PSScriptRoot 'transfer.local.json'),
    [switch]$ConfirmTransfer
)
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'Tools/DelphiTransfer/DelphiTransfer.csproj'
if (-not (Test-Path -LiteralPath $project)) {
    throw 'Keep this script in the root of the extracted Venture repository.'
}
$Mode = $Mode.ToLowerInvariant()
if ($Mode -eq 'apply' -and -not $ConfirmTransfer) {
    throw 'Back up the databases, stop the API, verify the mapping and run check before apply -ConfirmTransfer.'
}
if ($Mode -ne 'self-test') {
    $Mapping = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Mapping)
    $keys = @('Legacy')
    if ($Mode -ne 'scan') { $keys += 'UserManagement' }
    if ($Mode -in @('check','apply')) { $keys += 'Application' }
    foreach ($key in $keys) {
        if ([string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable("ConnectionStrings__$key"))) {
            throw "Set ConnectionStrings__$key in the current PowerShell session."
        }
    }
}
function Invoke-DelphiTransfer {
    param([string]$Operation)
    $arguments = @($Operation)
    if ($Operation -ne 'self-test') { $arguments += $Mapping }
    & dotnet run --project $project --configuration Release --no-build -- @arguments
    if ($LASTEXITCODE -ne 0) { throw "Delphi transfer stopped during $Operation." }
}
& dotnet build $project --configuration Release
if ($LASTEXITCODE -ne 0) { throw 'Build failed. Verify the .NET 10 SDK and local EPC packages.' }
if ($Mode -eq 'apply') { Invoke-DelphiTransfer 'check' }
Invoke-DelphiTransfer $Mode
