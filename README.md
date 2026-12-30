[![NuGet](https://img.shields.io/nuget/v/SkyCD.Extensions.CommandDotNet.I18Next?style=flat-square&logo=nuget)](https://www.nuget.org/packages/SkyCD.Extensions.CommandDotNet.I18Next)
[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Extensions.CommandDotNet.I18Next?style=flat-square&label=license)](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.I18Next/blob/main/LICENSE)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Extensions.CommandDotNet.I18Next/package.yml?style=flat-square&branch=main&label=build)](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.I18Next/actions/workflows/package.yml)

# SkyCD.Extensions.CommandDotNet.I18Next

A .NET 10 integration for connecting an application's [I18Next.Net](https://github.com/DarkLiKally/I18Next.Net)
instance to CommandDotNet help and diagnostics.

## Installation

Install the [NuGet.org package](https://www.nuget.org/packages/SkyCD.Extensions.CommandDotNet.I18Next) in your .NET 10 project.

```sh
dotnet add package SkyCD.Extensions.CommandDotNet.I18Next --version 0.2.1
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
language, default namespace, and fallbacks. CommandDotNet keeps literal attribute text and default framework
resources when the provider has no translation.

CommandDotNet 8 keeps framework resources process-wide. Calling `UseI18n`
updates those resources. Hosts with several runners using different
lookups must coordinate their configuration and execution.

## Related packages

- [SkyCD.Extensions.CommandDotNet](https://www.nuget.org/packages/SkyCD.Extensions.CommandDotNet)
- [SkyCD.Extensions.CommandDotNet.DryIoc](https://www.nuget.org/packages/SkyCD.Extensions.CommandDotNet.DryIoc)

## Testing & Quality

```sh
dotnet restore --locked-mode
dotnet format --verify-no-changes --no-restore
dotnet test -c Release --no-restore
```

CI runs on Linux, Windows, and macOS ARM64. Version tags publish to NuGet.org.
The [BSD-2-Clause license](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.I18Next/blob/main/LICENSE) is included in the package.
