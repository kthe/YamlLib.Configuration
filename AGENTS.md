# YamlLib.Configuration contributor instructions

- Read the owning implementation and relevant tests before editing. Preserve
  unrelated work and keep changes focused.
- Preserve public signatures, nullability, defaults, configuration precedence,
  optional-file behavior, reload behavior, and caller-owned stream lifetime.
- Keep all four library target frameworks working. Do not edit generated output.
- Treat YAML as untrusted: retain input/depth, duplicate-key, alias, and mapping
  checks. Do not swallow cancellation, I/O, or parse failures.
- Never put credentials in source, fixtures, logs, or documentation.
- Update both READMEs when consumer behavior changes. Add focused tests for
  behavior introduced or fixed; preserve the public API snapshot unless an
  intentional API change requires additions.
- Build with warnings as errors. Run focused tests first, then the solution
  tests, Markdown/dependency checks, pack, demo, and benchmark smoke check listed
  in [CONTRIBUTING.md](CONTRIBUTING.md).
- A benchmark `Dry` run is not timing evidence. Measure before making a
  performance claim.
- Use SemVer 2.0.0 independently of YamlLib. Start at `1.0.0`; use major versions
  for breaking behavior/API changes or dropped frameworks, minor versions for
  compatible features, and patch versions for compatible fixes.
- Package versions omit `v`; Git release tags include it. Keep versions and
  changelog consistent; never reuse published versions or move published tags.
- Release candidates stay manual and are built only from `main`. NuGet
  publication runs from an immutable GitHub release tag through
  `publish-nuget.yml`, uses OIDC trusted publishing, and executes in the
  dedicated `nuget.org` environment without a long-lived key.
- Keep the trusted publishing policy restricted to `kthe/YamlLib.Configuration`,
  `publish-nuget.yml`, the `nuget.org` environment, and the exact
  `YamlLib.Configuration` package ID scope.
- Keep `main` as the only release source while there is one active stable line.
  Create a maintenance branch only for a separately supported older line.
