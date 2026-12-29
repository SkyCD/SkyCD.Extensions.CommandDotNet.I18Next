[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Extensions.CommandDotNet.I18n?style=flat-square&label=license)](LICENSE)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Extensions.CommandDotNet.I18n/package.yml?style=flat-square&branch=main&label=build)](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.I18n/actions/workflows/package.yml)

# SkyCD.Extensions.CommandDotNet.I18n

A .NET 10 integration for connecting an application's i18n provider to
CommandDotNet help and diagnostics. It works directly with CommandDotNet.

## Installation

Configure authentication for the [SkyCD NuGet feed](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-nuget-registry),
then run this from the consuming project directory.

```sh
dotnet add package SkyCD.Extensions.CommandDotNet.I18n --version 0.1.0
```

## Usage

```csharp
using CommandDotNet;
using SkyCD.Extensions.CommandDotNet.I18n;

return new AppRunner<CatalogCommands>()
    .UseI18n(key => translations.TryGetValue(key, out var value) ? value : null)
    .Run(args);

public sealed class CatalogCommands
{
    [Command("open", Description = "commands.open.description")]
    public void Open(string path) { }
}
```

Attribute descriptions are looked up using their declared keys. CommandDotNet
framework text uses resource member names such as `Help_Usage`. Pass
`translateFramework` if you keep those strings in a separate catalog. Return
`null` for missing translations so default text is preserved. The application
owns locale selection and translation catalogs.

CommandDotNet 8 keeps framework resources process-wide. Calling `UseI18n`
updates those resources. Hosts with several runners using different
lookups must coordinate their configuration and execution.

## Testing & Quality

```sh
dotnet restore --locked-mode
dotnet format --verify-no-changes --no-restore
dotnet test -c Release --no-restore
```

CI runs on Linux, Windows, and macOS. Version tags publish to GitHub Packages.
The [BSD-2-Clause license](LICENSE) is included in the package.
