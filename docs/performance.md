# Configuration provider performance

## Reference

Measured on 2026-12-05 using a clean source checkout at
`ea535e12b2e3ce05ff187920e3b1288c770fc630`.

| Component | Version |
| --- | --- |
| YamlLib.Configuration | 1.0.1 source checkout |
| YamlLib dependency | 1.0.0 NuGet package |
| Microsoft.Extensions.Configuration.FileExtensions | 10.0.13 |
| BenchmarkDotNet | 0.15.8 |
| .NET runtime | 10.0.15, Windows x64 RyuJIT |
| .NET SDK | 11.0.100 |
| Machine | Windows 11 10.0.26300.9974; Ryzen 5 5600X; 6 cores / 12 logical processors |

[Measured table](../README.md#configuration-provider) ·
[Unrounded CSV](performance/provider-load.csv) ·
[Raw JSON with statistics](performance/provider-load.json)

## Workload and limits

Each operation creates a `YamlConfigurationProvider` and loads it from a new
`MemoryStream` over prebuilt UTF-8 YAML. Each of 1, 64, or 1,024 services has
Name, Port, Enabled, and two Tags values. Fixture construction is outside
measurement; provider construction, parsing, and configuration flattening are
inside measurement. Every fixture value is checked before timing starts.
Disk I/O, host startup, reload watching, and options binding
are not measured.

ShortRun uses one process launch, three warmups, and three measured iterations.
Error is the half-width of the 99.9% confidence interval; broad intervals limit
precision. Allocation is cumulative managed bytes per load, including temporary
objects and stored configuration values, not input size or retained memory.
BenchmarkDotNet's KB units use 1,024 bytes (KiB).

There is no JSON-provider baseline and no generated-provider mode in this
benchmark. The core serializer charts shown in the READMEs are a separate
[typed serialization comparison](https://github.com/kthe/YamlLib/blob/v1.0.2/docs/performance.md),
not measurements of this provider or evidence of feature/API interchangeability.

## Reproduce

From the repository, with the .NET 11 SDK and .NET 10 runtime installed:

```powershell
pwsh -File tools\Run-Benchmarks.ps1 -Job Short
```

Results are written to `artifacts\benchmarks\results`. `-Job Dry` checks that the
workload runs but is not timing evidence.
