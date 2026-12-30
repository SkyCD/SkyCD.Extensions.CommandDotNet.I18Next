[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Extensions.CommandDotNet.I18Next?style=flat-square&label=license)](LICENSE)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Extensions.CommandDotNet.I18Next/package.yml?style=flat-square&branch=main&label=build)](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.I18Next/actions/workflows/package.yml)

# SkyCD.Extensions.CommandDotNet.I18Next

A .NET 10 integration for connecting an application's [I18Next.Net](https://github.com/DarkLiKally/I18Next.Net)
instance to CommandDotNet help and diagnostics.

## Installation

Configure authentication for the [SkyCD NuGet feed](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-nuget-registry),
then run this from the consuming project directory.

```sh
dotnet add package SkyCD.Extensions.CommandDotNet.I18Next --version 0.2.0
```

The package accepts CommandDotNet 8.1.1 through 9.x and
I18Next.Net.Abstractions 2.x. The integration test uses CommandDotNet 8.1.1
and the I18Next.Net.Abstractions 2.0.0 contract.

## Usage

```csharp
using CommandDotNet;
using SkyCD.Extensions.CommandDotNet.I18Next;

return new AppRunner<CatalogCommands>()
    .UseI18n(i18n)
    .Run(args);

public sealed class CatalogCommands
{
    [Command("open", Description = "commands.open.description")]
    public void Open(string path) { }
}
```

Pass your configured `II18Next` instance. Attribute descriptions use their
declared keys and framework text uses CommandDotNet resource member names such
as `Help_Usage`. Lookups use the instance's settings, including the active
language, default namespace, and fallbacks. CommandDotNet keeps its default
text when the provider has no translation.

If your catalogs use different key names, pass a key mapping to
`UseI18n(i18n, mapKey)`. The mapper returns a catalog key. I18Next still
performs the lookup and handles fallbacks.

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
