# Bootstrap package

`YamlLib.1.0.0.nupkg` is the prerelease bridge used by clean clones and CI until
`YamlLib 1.0.0` is manually published to NuGet.org. It is not a release output of
this repository.

SHA-256:

```text
449A23BE6228C22C09727608954ED38E94BF4FEA7EBD58B5ED58A2A41B183BD9
```

Regenerate it from a checkout beside this repository:

```powershell
dotnet pack ..\1003-yaml\src\YamlLib\YamlLib.csproj -c Release `
  -o bootstrap-packages /p:Version=1.0.0
```

Remove this directory and the `bootstrap` source from `NuGet.Config` after
`YamlLib 1.0.0` is available on NuGet.org.
