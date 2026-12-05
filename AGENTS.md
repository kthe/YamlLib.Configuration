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
- Keep release automation manual and non-publishing unless a separately reviewed
  change explicitly enables NuGet publication. Do not publish, push, or change
  repository visibility without user authorization.
