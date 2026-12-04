# YamlLib.Configuration

`YamlLib.Configuration` loads `.yaml` and `.yml` files through
`Microsoft.Extensions.Configuration`. It is a companion package to
[YamlLib](https://github.com/kthe/1003-yaml).

## Requirements

- .NET 11 SDK for development
- Compatible runtime: .NET Standard 2.0 or later, including .NET 10 and .NET 11

## Install

```powershell
dotnet add package YamlLib
dotnet add package YamlLib.Configuration
```

## Use YAML configuration

```csharp
using Microsoft.Extensions.Configuration;
using YamlLib.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .AddYamlFile("appsettings.yaml", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();
```

Later sources retain normal precedence. To add conventional appsettings files:

```csharp
builder.Configuration.AddYamlAppSettings(
    builder.Environment.EnvironmentName,
    optional: false,
    reloadOnChange: true);
```

`AddYamlAppSettings` places `appsettings.yaml` and
`appsettings.{Environment}.yaml` beside matching JSON sources. Use `AddYamlFile`
for `.yml` or custom filenames.

## Input constraints

A configuration file must contain one mapping document. Aliases, duplicate keys,
merge keys, and non-scalar keys are rejected. Input is limited to 64 nested levels
and 4 Mi UTF-16 characters by default.

Set a lower bound when an application accepts untrusted YAML:

```csharp
builder.Configuration.AddYamlFile(source =>
{
    source.Path = "appsettings.yaml";
    source.MaxInputLength = 256 * 1024;
});
```

## Build and test

```powershell
dotnet restore YamlLib.Configuration.slnx
dotnet test YamlLib.Configuration.slnx -c Release
dotnet pack src\YamlLib.Configuration\YamlLib.Configuration.csproj -c Release -o artifacts\packages
```

When this repository is cloned beside `1003-yaml`, the projects automatically use
the sibling core project. Clean standalone clones use the verified
[`1.0.0` bootstrap package](bootstrap-packages/README.md) until `YamlLib 1.0.0`
is manually published to NuGet.org. After that publication, the bootstrap source
can be removed.

## Reproduce performance measurements

Run the provider benchmark from the repository root:

```powershell
pwsh -File tools\Run-Benchmarks.ps1 -Job Short
```

The benchmark uses deterministic YAML with 1, 64, and 1,024 services and records
mean time plus managed allocations. Reports are written to
`artifacts\benchmarks\results`. Use `-Job Dry` only for a functional smoke test;
use `-Job Short` for timing data.

## Feedback

Report bugs and request features in
[GitHub Issues](https://github.com/kthe/YamlLib.Configuration/issues).

[Changelog](CHANGELOG.md) · [MIT license](LICENSE)
