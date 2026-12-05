# Security policy

YamlLib.Configuration is preparing its first stable release. After publication,
security fixes will target the latest supported stable release. No support
commitment is made for unpublished local builds or older prerelease versions.

## Report a vulnerability privately

Use [GitHub private vulnerability reporting](https://github.com/kthe/YamlLib.Configuration/security/advisories/new)
when available. If that channel is unavailable, open an issue requesting a
private reporting channel without including vulnerability details.

Include the affected version/runtime, a minimal sanitized reproduction, impact,
and any proposed mitigation. Do not include credentials or private configuration.
Please avoid publishing exploit details before maintainers can investigate and
coordinate a fix. Response and resolution times are not guaranteed.

## Configuration safety

Configuration input is limited to one mapping document, 64 nested levels, and
4 Mi UTF-16 characters by default. Aliases, merge keys, duplicate keys, and
non-scalar keys are rejected. Applications can lower `MaxInputLength` and should
restrict access to configuration files and their directories.

These checks are resource bounds, not a guarantee that any input is safe. Never
commit real secrets to example YAML or issue reports. See the
[README](README.md#input-constraints) for configuration limits.
