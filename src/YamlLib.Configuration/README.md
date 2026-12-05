# YamlLib.Configuration

Load `.yaml` and `.yml` files through `Microsoft.Extensions.Configuration`.
This package is maintained in
[its own repository](https://github.com/kthe/YamlLib.Configuration).

**Included library assets:** .NET 10, .NET 11, .NET Standard 2.0 and 2.1.
**Tested runtimes:** .NET 10 and .NET 11.

NuGet search badges also show [computed compatibility](https://learn.microsoft.com/nuget/consume-packages/finding-and-choosing-packages#determine-supported-frameworks)
with older frameworks; those are not additional packaged or tested targets.

## Install

[Download YamlLib.Configuration 1.0.0 from NuGet](https://www.nuget.org/packages/YamlLib.Configuration/1.0.0).

```shell
dotnet add package YamlLib.Configuration --version 1.0.0
```

YamlLib is installed automatically as a dependency.

```csharp
using Microsoft.Extensions.Configuration;
using YamlLib.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddYamlFile("appsettings.yaml")
    .Build();

Console.WriteLine(configuration["App:Port"]);
```

For example:

```yaml
App:
  Port: 8080
```

Copy `appsettings.yaml` beside the executable by adding this to your project:

```xml
<ItemGroup>
  <None Update="appsettings.yaml" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

`AddYamlFile` follows the file-provider conventions of `AddJsonFile` or
`AddIniFile`. Later configuration sources
keep their normal precedence, so YAML can be used alongside JSON and environment
variables.

In an ASP.NET Core app, add conventional YAML appsettings files alongside JSON:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddYamlAppSettings(builder.Environment.EnvironmentName);
```

`AddYamlAppSettings` adds `appsettings.yaml` and
`appsettings.{Environment}.yaml` immediately after matching JSON sources. Later
providers retain their precedence. If a matching JSON source is absent, its YAML
source is appended instead. Use `AddYamlFile` for `.yml` or custom file names.

`AddYamlFile` defaults to a required file without reloads. `AddYamlAppSettings`
defaults to optional files with reloads; when its base file is required, the
environment-specific file remains optional.

The configuration file must contain one mapping document. Aliases, duplicate keys,
merge keys, and non-scalar keys are rejected.

Configuration input is limited to 64 nested levels and 4 Mi UTF-16 characters by
default. Set `YamlConfigurationSource.MaxInputLength` in the source callback when
your application needs a lower bound:

```csharp
builder.Configuration.AddYamlFile(source =>
{
    source.Path = "appsettings.yaml";
    source.MaxInputLength = 256 * 1024;
});
```

## Performance

### Configuration provider

Measured provider loads on .NET 10.0.15, Windows x64, Ryzen 5 5600X:

| Services | Mean load time | 99.9% CI half-width | Managed allocation |
| --- | ---: | ---: | ---: |
| 1 | 1.546 us | 0.4192 us | 13.29 KiB |
| 64 | 63.992 us | 13.8367 us | 104.81 KiB |
| 1,024 | 1,280.851 us | 409.6745 us | 1,699.92 KiB |

The ShortRun creates and loads a provider from prebuilt UTF-8 bytes; it excludes
disk I/O and options binding. Three warmups and three measured iterations mean
timing uncertainty is substantial. Versions: Configuration **1.0.0 source
checkout**, YamlLib **1.0.0**, Microsoft.Extensions.Configuration.FileExtensions
**10.0.13**, BenchmarkDotNet **0.15.8**, SDK **11.0.100**.
[Provider results and methodology](https://github.com/kthe/YamlLib.Configuration/blob/v1.0.0/docs/performance.md).

### Core typed serialization

These charts measure **YamlLib 1.0.1 typed serializers**, not Configuration
provider loading. They include runtime/generated YamlLib and System.Text.Json,
and YamlDotNet, at three sizes on .NET 10 and .NET 11.
In this warmed workload, YamlLib's times and allocations are closer to
System.Text.Json than to YamlDotNet. This is not a universal ranking or a claim
of format, feature, or API equivalence.

![Core typed serialization read/write speed](https://raw.githubusercontent.com/kthe/YamlLib/v1.0.1/docs/performance/speed.svg)

![Core typed serialization managed allocations](https://raw.githubusercontent.com/kthe/YamlLib/v1.0.1/docs/performance/allocation.svg)

Reference: YamlDotNet **18.1.0**, System.Text.Json **10.0.15 / 11.0.0**,
BenchmarkDotNet **0.16.0-preview.2**, SDK **11.0.100**. Five measured iterations;
identical YAML inputs, equivalent JSON values, warmed contracts, one machine.
[Core results and methodology](https://github.com/kthe/YamlLib/blob/v1.0.1/docs/performance.md).

## Typed models and YAML document editing

Use **YamlLib** directly to serialize/deserialize C# models, use source-generated
contracts, or inspect/edit a YAML document tree. This Configuration package
instead loads YAML into string-valued `IConfiguration` keys.

[Download YamlLib from NuGet](https://www.nuget.org/packages/YamlLib/1.0.1) ·
[Serialization and editing examples](https://github.com/kthe/YamlLib#get-started) ·
[Source-generation examples](https://github.com/kthe/YamlLib#source-generated-serialization) ·
[Source repository](https://github.com/kthe/YamlLib)

YamlLib is installed automatically; add a direct package reference when your
application also calls its APIs.

## Feedback

Report issues or request features at
[github.com/kthe/YamlLib.Configuration/issues](https://github.com/kthe/YamlLib.Configuration/issues).

[Examples and benchmarks](https://github.com/kthe/YamlLib.Configuration) ·
[Changelog](https://github.com/kthe/YamlLib.Configuration/blob/main/CHANGELOG.md) ·
[Security policy](https://github.com/kthe/YamlLib.Configuration/blob/main/SECURITY.md) ·
[MIT license](https://github.com/kthe/YamlLib.Configuration/blob/main/LICENSE)
