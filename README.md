# YamlLib.Configuration

`YamlLib.Configuration` loads `.yaml` and `.yml` files through
`Microsoft.Extensions.Configuration`. It is a companion package to
[YamlLib](https://github.com/kthe/YamlLib).

[![CI](https://github.com/kthe/YamlLib.Configuration/actions/workflows/ci.yml/badge.svg)](https://github.com/kthe/YamlLib.Configuration/actions/workflows/ci.yml)

## Requirements

- .NET 11 SDK for development
- Targets .NET Standard 2.0, .NET Standard 2.1, .NET 10, and .NET 11
- Depends on [YamlLib 1.0.0](https://www.nuget.org/packages/YamlLib/1.0.0)
  and Microsoft.Extensions.Configuration 10.0.13 or newer

## Install

`YamlLib 1.0.0` is published on NuGet.org. `YamlLib.Configuration 1.0.0` is
being prepared for its own release; it is not published yet. Until then, use
the [local package instructions](#try-configuration-before-publication).
After Configuration is published:

```shell
dotnet add package YamlLib.Configuration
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
as with the JSON provider. For typed YAML serialization or document editing,
use YamlLib directly.

The [demo application](samples/YamlLib.Configuration.Demo) shows host integration,
options binding, environment/command-line overrides, and YAML round trips:

```powershell
dotnet run --project samples\YamlLib.Configuration.Demo -c Release
```

## Try Configuration before publication

Run these commands from this repository in PowerShell. YamlLib and the Microsoft
dependencies are restored from NuGet.org; no adjacent YamlLib checkout or
bootstrap package is needed.

```powershell
$feed = Join-Path (Get-Location) 'artifacts\local-feed'
dotnet pack src\YamlLib.Configuration\YamlLib.Configuration.csproj -c Release -o $feed
```

In a separate consumer project, create a local `NuGet.Config` if it does not
already have one, then add the absolute path of that feed:

```powershell
dotnet new nugetconfig
dotnet nuget add source "<absolute-feed-path>" --name YamlLib-local --configfile NuGet.Config
dotnet add package YamlLib.Configuration --version 1.0.0
```

Keep NuGet.org configured as well for the Microsoft.Extensions dependencies. Do
not overwrite an existing `NuGet.Config`; add the source to that file instead.
NuGet caches packages by version. When testing a rebuilt unpublished package,
use an isolated consumer cache or a new prerelease version rather than replacing
a published package.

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

```powershell
pwsh -File tools\Run-Benchmarks.ps1 -Job Dry
pwsh -File tools\Run-Benchmarks.ps1 -Job Short
```

`Dry` checks that the benchmark workloads run; it is not timing evidence.
`Short` records measurements in `artifacts\benchmarks\results`. Report the
runtime, workload, machine, and measurement uncertainty with any performance
claim. The core library's serialization charts do not measure this configuration
provider.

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
