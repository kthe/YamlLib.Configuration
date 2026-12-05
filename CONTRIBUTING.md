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

The release workflow is manual and non-publishing. Publishing requires separate
maintainer authorization; preparing an artifact does not publish a release.

1. Confirm the dependency exists on NuGet.org and CI passes for the exact commit.
2. Update the changelog and both READMEs for the release being published.
3. Configure the `release` environment to allow only the `main` branch, with
   no tag deployment rules or administrator bypass. Run **Prepare release package** from `main` with
   the intended SemVer version; other refs must fail before privileged packing.
4. Check the candidate's version, source commit, README, XML docs, framework
   assets, dependencies, and build attestation.
5. With explicit authorization, create the matching immutable Git tag at that
   commit so tag-pinned README links resolve. Manually upload the exact candidate
   package and symbols to NuGet.org. Wait for validation/indexing and verify a
   fresh restore.
6. Publish the matching GitHub release, attach the validated artifacts, and
   link the published NuGet package.

Do not enable automatic NuGet publication as part of routine release work.

## Reporting issues

Include a minimal YAML example, expected/actual values, runtime and package
versions, and the order of configuration providers. Remove credentials and
private settings. For suspected vulnerabilities, use [SECURITY.md](SECURITY.md)
instead of posting exploit details in a public issue.
