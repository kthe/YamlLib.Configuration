# YamlLib.Configuration

`YamlLib.Configuration` loads `.yaml` and `.yml` files through
`Microsoft.Extensions.Configuration`. It is a companion package to
[YamlLib](https://github.com/kthe/YamlLib).

## Requirements

- .NET 11 SDK for development
- Targets .NET Standard 2.0, .NET Standard 2.1, .NET 10, and .NET 11

## Install

The packages are not yet published on NuGet.org. Until publication, build and
install them from a local feed using the instructions below. Once published:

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

## Try the packages before publication

With both repositories checked out next to one another, run these commands from
the configuration repository in PowerShell:

```powershell
$feed = Join-Path (Get-Location) 'artifacts\local-feed'
dotnet pack ..\YamlLib\src\YamlLib\YamlLib.csproj -c Release -o $feed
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
Both local packages must be available to the consumer. NuGet caches packages by
version, so rebuilding an unpublished package with the same version can require
clearing that package from the consumer's NuGet cache or using a fresh package
version.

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

Until `YamlLib 1.0.0` is published on NuGet.org, this repository uses the verified
[`1.0.0` bootstrap package](bootstrap-packages/README.md). After that publication,
remove the bootstrap source and package.

## Feedback

Report bugs and request features in
[GitHub Issues](https://github.com/kthe/YamlLib.Configuration/issues).

[Changelog](CHANGELOG.md) · [MIT license](LICENSE)
