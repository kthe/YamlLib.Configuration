[CmdletBinding()]
param(
    [string]$Solution = (Join-Path (Join-Path $PSScriptRoot "..") "YamlLib.Configuration.slnx")
)

$ErrorActionPreference = "Stop"
$solutionPath = (Resolve-Path $Solution).Path

dotnet restore $solutionPath /p:NuGetAuditMode=all
if ($LASTEXITCODE -ne 0) {
    throw "NuGet restore audit failed."
}

$output = & dotnet list $solutionPath package --vulnerable --include-transitive 2>&1
$output | ForEach-Object { Write-Host $_ }
if ($LASTEXITCODE -ne 0) {
    throw "NuGet vulnerability listing failed."
}

if (($output -join [Environment]::NewLine) -match '(?m)has the following vulnerable packages') {
    throw "One or more known vulnerable NuGet packages were found."
}
