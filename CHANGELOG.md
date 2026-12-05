# Changelog

## 1.0.1

- Refresh provider-load measurements and verify every fixture value before timing.
- Include YamlLib 1.0.2 charts measured against YamlDotNet 18.1.1 with stable BenchmarkDotNet 0.15.8.
- Add regression checks for culture, duplicate keys, aliases, and depth.
- Keep the YamlLib 1.0.0 minimum dependency and existing configuration behavior.

## 1.0.0

Initial standalone release of `YamlLib.Configuration`.

- Load `.yaml` and `.yml` files through `Microsoft.Extensions.Configuration`.
- Add conventional YAML appsettings files alongside JSON configuration.
- Enforce configuration-specific input and nesting limits.
- Support reload-on-change and explicit file providers.
- Include focused functional, public-API, and reproducible benchmark coverage.
- Restore the published YamlLib 1.0.0 dependency directly from NuGet.org.
- Include measured provider results and clearly attributed core serializer charts.
- Provide direct NuGet downloads and links explaining each package's purpose.
- Restrict manual release candidates to main and a branch-restricted environment.
