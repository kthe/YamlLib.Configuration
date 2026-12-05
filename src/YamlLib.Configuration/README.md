# YamlLib.Configuration

Load `.yaml` and `.yml` files through `Microsoft.Extensions.Configuration`.
This package is maintained in
[its own repository](https://github.com/kthe/YamlLib.Configuration).

## Install

YamlLib 1.0.0 is available on NuGet.org. This companion package is being prepared
for its first release. Until it is published, see the
[local package instructions](https://github.com/kthe/YamlLib.Configuration#try-configuration-before-publication).
After Configuration is published:

```shell
dotnet add package YamlLib.Configuration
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

## Feedback

Report issues or request features at
[github.com/kthe/YamlLib.Configuration/issues](https://github.com/kthe/YamlLib.Configuration/issues).

[Examples and benchmarks](https://github.com/kthe/YamlLib.Configuration) ·
[Changelog](https://github.com/kthe/YamlLib.Configuration/blob/main/CHANGELOG.md) ·
[Security policy](https://github.com/kthe/YamlLib.Configuration/blob/main/SECURITY.md) ·
[MIT license](https://github.com/kthe/YamlLib.Configuration/blob/main/LICENSE)
