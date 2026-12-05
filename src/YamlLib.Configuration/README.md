# YamlLib.Configuration

Load `.yaml` and `.yml` files through `Microsoft.Extensions.Configuration`.
This package is maintained in
[its own repository](https://github.com/kthe/YamlLib.Configuration).

## Install

The packages are not yet published on NuGet.org. For a local pre-publication
build, see the [repository installation instructions](https://github.com/kthe/YamlLib.Configuration#try-the-packages-before-publication).
Once published:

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

`AddYamlFile` works like `AddJsonFile` or `AddIniFile`. Later configuration sources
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
