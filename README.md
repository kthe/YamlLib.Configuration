# YamlLib.Configuration

`YamlLib.Configuration` loads `.yaml` and `.yml` files through
`Microsoft.Extensions.Configuration` into `IConfiguration` for ASP.NET Core and
other .NET applications. Use it for YAML appsettings, environment overrides, and
reload-on-change.

[![CI](https://github.com/kthe/YamlLib.Configuration/actions/workflows/ci.yml/badge.svg)](https://github.com/kthe/YamlLib.Configuration/actions/workflows/ci.yml)

## Requirements

- .NET 11 SDK for development
- Included library assets: .NET 10, .NET 11, .NET Standard 2.0 and 2.1
- Tested runtimes: .NET 10 and .NET 11
- Depends on [YamlLib 1.0.0](https://www.nuget.org/packages/YamlLib/1.0.0)
  and Microsoft.Extensions.Configuration 10.0.13 or newer

NuGet search badges also show [computed compatibility](https://learn.microsoft.com/nuget/consume-packages/finding-and-choosing-packages#determine-supported-frameworks)
with older frameworks; those are not additional packaged or tested targets.

## Install

[Download YamlLib.Configuration 1.0.0 from NuGet](https://www.nuget.org/packages/YamlLib.Configuration/1.0.0).

```shell
dotnet add package YamlLib.Configuration --version 1.0.0
```

YamlLib is installed automatically as a dependency.

## Use YAML configuration

```csharp
using Microsoft.Extensions.Configuration;
using YamlLib.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddYamlFile("appsettings.yaml")
    .Build();

Console.WriteLine(configuration["App:Port"]);
```

For example, `appsettings.yaml` can contain:

```yaml
App:
  Port: 8080
```

The sample reads beside the application executable. Ensure the file is copied
to the output directory, for example by adding this to your project:

```xml
<ItemGroup>
  <None Update="appsettings.yaml" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

Later configuration sources take precedence. In an ASP.NET Core app, add
conventional appsettings files:

```csharp
builder.Configuration.AddYamlAppSettings(
    builder.Environment.EnvironmentName,
    optional: false,
    reloadOnChange: true);
```

`AddYamlAppSettings` places `appsettings.yaml` and
`appsettings.{Environment}.yaml` immediately after matching JSON sources. Later
providers, such as environment variables, retain their precedence. When a
matching JSON source is absent, its YAML source is appended instead. Use
`AddYamlFile` for `.yml` or custom filenames.

The base file is required when `optional: false`; the environment-specific file
remains optional. `AddYamlFile` defaults to a required file without reloads;
`AddYamlAppSettings` defaults to optional files with reloads enabled.

### Bind application settings

Add `Microsoft.Extensions.Configuration.Binder` to bind a section to a model:

```csharp
var settings = configuration.GetSection("App").Get<AppSettings>()
    ?? throw new InvalidOperationException("The App section is missing.");

Console.WriteLine(settings.Port);

public sealed class AppSettings
{
    public int Port { get; set; }
}
```

Nested mappings use colon-separated configuration keys; sequence elements use
numeric indexes, such as `App:Features:0`. Configuration values are strings, just
as with the JSON provider.

The [demo application](samples/YamlLib.Configuration.Demo) shows host integration,
options binding, environment/command-line overrides, and YAML round trips:

```powershell
dotnet run --project samples\YamlLib.Configuration.Demo -c Release
```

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
dotnet restore YamlLib.Configuration.slnx --force --no-cache
dotnet test YamlLib.Configuration.slnx -c Release
dotnet pack src\YamlLib.Configuration\YamlLib.Configuration.csproj -c Release -o artifacts\packages
pwsh -File tools\Verify-Markdown.ps1
pwsh -File tools\Verify-NuGetSecurity.ps1
```

CI tests .NET 10 and .NET 11 on Windows, Linux, and macOS. The package job builds
all four library targets, checks the public API, audits dependencies, validates
Markdown, packs the library, and runs a benchmark smoke check.

## Benchmarks

### Configuration provider

Measured provider loads on .NET 10.0.15, Windows x64, Ryzen 5 5600X:

| Services | Mean load time | 99.9% CI half-width | Managed allocation |
| --- | ---: | ---: | ---: |
| 1 | 1.546 us | 0.4192 us | 13.29 KiB |
| 64 | 63.992 us | 13.8367 us | 104.81 KiB |
| 1,024 | 1,280.851 us | 409.6745 us | 1,699.92 KiB |

This ShortRun uses three warmups and three measured iterations. It creates and
loads a provider from prebuilt UTF-8 bytes, without disk I/O or options binding.
It has no JSON-provider baseline and does not measure generated serialization.
See [versions, raw results, and reproduction](docs/performance.md).

### Core typed serialization

The following charts measure **YamlLib 1.0.1 typed serializers**, not this
configuration provider. They include runtime/generated YamlLib and
System.Text.Json, and YamlDotNet, at three input sizes on .NET 10 and .NET 11.
In this warmed workload, YamlLib's times and allocations are closer to
System.Text.Json than to YamlDotNet; this is not a universal ranking or a claim
of format, feature, or API equivalence.

![Core typed serialization read/write speed](https://raw.githubusercontent.com/kthe/YamlLib/v1.0.1/docs/performance/speed.svg)

![Core typed serialization managed allocations](https://raw.githubusercontent.com/kthe/YamlLib/v1.0.1/docs/performance/allocation.svg)

Reference: YamlDotNet **18.1.0**, System.Text.Json **10.0.15 / 11.0.0**,
BenchmarkDotNet **0.16.0-preview.2**, SDK **11.0.100**. Five measured iterations;
identical YAML inputs, equivalent JSON values, warmed contracts, one machine.
[Core results and methodology](https://github.com/kthe/YamlLib/blob/v1.0.1/docs/performance.md).

Reproduce the provider benchmark:

```powershell
pwsh -File tools\Run-Benchmarks.ps1 -Job Dry
pwsh -File tools\Run-Benchmarks.ps1 -Job Short
```

`Dry` checks that the benchmark workloads run; it is not timing evidence.
`Short` records measurements in `artifacts\benchmarks\results`. Report the
runtime, workload, machine, and measurement uncertainty with any performance
claim. The core library's serialization charts do not measure this configuration
provider.

## Typed models and YAML document editing

Use **YamlLib** directly to serialize C# models to YAML, deserialize YAML into
models, opt into source-generated contracts, or inspect/edit a YAML document
tree. Configuration instead flattens YAML into string-valued `IConfiguration`
keys; it does not provide those serializer APIs.

[Download YamlLib from NuGet](https://www.nuget.org/packages/YamlLib/1.0.1) ·
[Serialization and editing examples](https://github.com/kthe/YamlLib#get-started) ·
[Source-generation examples](https://github.com/kthe/YamlLib#source-generated-serialization) ·
[Source repository](https://github.com/kthe/YamlLib)

YamlLib is already installed as this package's dependency; add a direct package
reference when your application also calls its APIs.

## Release and contribution

This repository is independently versioned using SemVer. The manual
[release workflow](https://github.com/kthe/YamlLib.Configuration/actions/workflows/release.yml)
validates, packs, and attests a candidate; it does not publish to NuGet.
See [CONTRIBUTING.md](CONTRIBUTING.md) for verification and release steps.

## Feedback

Report bugs and request features in
[GitHub Issues](https://github.com/kthe/YamlLib.Configuration/issues).

[Changelog](CHANGELOG.md) · [Contributing](CONTRIBUTING.md) ·
[Security policy](SECURITY.md) · [Code of conduct](CODE_OF_CONDUCT.md) ·
[MIT license](LICENSE)
