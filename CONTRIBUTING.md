# Contributing

YamlLib.Configuration is an MIT-licensed companion to
[YamlLib](https://github.com/kthe/YamlLib). Contributions are welcome through
[issues](https://github.com/kthe/YamlLib.Configuration/issues) and pull requests.
Follow the [code of conduct](CODE_OF_CONDUCT.md).

## Development

Install the .NET 11 SDK selected by `global.json`, the .NET 10 runtime for the
multi-target tests, and PowerShell 7 for the verification scripts. Dependencies,
including the published YamlLib 1.0.0 package, restore from NuGet.org.

```powershell
dotnet restore YamlLib.Configuration.slnx
dotnet build YamlLib.Configuration.slnx -c Release
dotnet test YamlLib.Configuration.slnx -c Release --no-build
pwsh -File tools\Verify-Markdown.ps1
pwsh -File tools\Verify-NuGetSecurity.ps1
dotnet pack src\YamlLib.Configuration\YamlLib.Configuration.csproj -c Release --no-build -o artifacts\packages
pwsh -File tools\Run-Benchmarks.ps1 -Job Dry
dotnet run --project samples\YamlLib.Configuration.Demo -c Release --no-build
```

The build treats warnings as errors and validates all supported package targets.
Run focused functional tests while developing, then the complete solution before
submitting a change to provider behavior or shared infrastructure.

Keep changes focused. Preserve source precedence, reload behavior, public
signatures/defaults, stream ownership, and input/depth checks. Add tests for
changed behavior and update both the repository and package READMEs. Update
the public API snapshot only for intentional API changes.

## Benchmarks

Use `tools\Run-Benchmarks.ps1 -Job Short` for measurements. The default `Dry`
job is only a functional smoke check. Report the SDK/runtime, machine, input,
results, and limitations; do not infer configuration performance from core
serialization benchmarks.

## Versioning

Use SemVer 2.0.0 independently of the core YamlLib version:

- `1.0.0` is the first stable Configuration release.
- Major versions cover breaking API/behavior changes or dropped frameworks.
- Minor versions add compatible functionality; patches make compatible fixes.
- Use prerelease versions such as `1.1.0-rc.1` for preview packages.
- Package versions omit `v`; matching Git tags include it, such as `v1.0.0`.
- Keep package metadata, the changelog, and the tag consistent. Never reuse a
  published package version or move a published release tag.

## Manual releases

The candidate workflow remains manual and non-publishing. NuGet publication is
separate and starts automatically only after the matching GitHub release is
published. It uses NuGet OIDC trusted publishing; no long-lived API key is
stored in the repository.

1. Confirm the dependency exists on NuGet.org and CI passes for the exact commit.
2. Update the changelog and both READMEs for the release being published.
3. Configure the `release` environment to allow only the `main` branch, with
   no tag deployment rules or administrator bypass. Run **Prepare release package** from `main` with
   the intended SemVer version; other refs must fail before privileged packing.
4. Check the candidate's version, source commit, README, XML docs, framework
   assets, dependencies, and build attestation.
5. Create the matching immutable Git tag and GitHub release with the validated
   package and symbols attached. Publication verifies the tag is reachable from
   `main`, validates and runs the tagged source, downloads those exact release
   assets, publishes them with a short-lived OIDC credential, and compares the
   NuGet payload after indexing.
6. Confirm the NuGet page and a fresh restore use the released version.

Use a maintenance branch only when an older stable line is separately supported.

## Reporting issues

Include a minimal YAML example, expected/actual values, runtime and package
versions, and the order of configuration providers. Remove credentials and
private settings. For suspected vulnerabilities, use [SECURITY.md](SECURITY.md)
instead of posting exploit details in a public issue.
