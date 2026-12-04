[CmdletBinding()]
param(
    [ValidateSet("Dry", "Short", "Default")]
    [string]$Job = "Dry"
)

$ErrorActionPreference = "Stop"
$root = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$artifacts = Join-Path $root "artifacts\benchmarks"
$arguments = @(
    "run",
    "-c", "Release",
    "--project", "benchmarks/YamlLib.Configuration.Benchmarks",
    "--",
    "--artifacts", $artifacts,
    "--filter", "*YamlConfigurationBenchmarks*"
)

if ($Job -ne "Default") {
    $arguments += @("--job", $Job.ToLowerInvariant())
}

Push-Location -LiteralPath $root
try {
    & dotnet @arguments
    if ($LASTEXITCODE -ne 0) {
        throw "BenchmarkDotNet failed with exit code $LASTEXITCODE."
    }
}
finally {
    Pop-Location
}

Write-Host "Benchmark reports: $artifacts\results"
if ($Job -eq "Dry") {
    Write-Host "Dry is a functional smoke run only; do not use it as timing evidence."
}
