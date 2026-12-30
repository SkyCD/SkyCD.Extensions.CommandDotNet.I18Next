using System;
using System.IO;
using System.Reflection;
using global::CommandDotNet;
using global::CommandDotNet.Rendering;
using I18Next.Net;
using SkyCD.Extensions.CommandDotNet.I18Next;
using Xunit;

namespace SkyCD.Extensions.CommandDotNet.I18Next.Tests;

[Collection(nameof(CommandDotNetResourcesCollection))]
public sealed class I18NextExtensionsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Help_LocalizesAttributeDescriptionsAndFrameworkHeadings(bool mapKeys)
    {
        using var output = new StringWriter();
        var previousResources = Resources.A;
        try
        {
            var i18n = DispatchProxy.Create<II18Next, TestTranslations>();
            ((TestTranslations)i18n).MapKeys = mapKeys;

            var runner = new AppRunner<RootCommand>();
            if (mapKeys)
            {
                runner.UseI18n(i18n, static key => key switch
                {
                    "commands.open.description" => "commands:open.description",
                    _ => $"framework:{key}"
                });
            }
            else
            {
                runner.UseI18n(i18n);
            }

            runner.Configure(config => config.Console = new CapturedConsole(output));

            Assert.Equal(0, runner.Run("open", "--help"));
            Assert.Contains("Atverti katalogą", output.ToString());
            Assert.Contains("Naudojimas", output.ToString());
            Assert.Contains("open <catalog-path>", output.ToString());
            Assert.Equal(new Resources().Help_Options, Resources.A.Help_Options);
        }
        finally
        {
            Resources.A = previousResources;
        }
    }

    public class TestTranslations : DispatchProxy
    {
        public bool MapKeys { get; set; }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            var translation = (MapKeys, args?[0]) switch
            {
                (false, "commands.open.description") or (true, "commands:open.description") => "Atverti katalogą",
                (false, "Help_Usage") or (true, "framework:Help_Usage") => "Naudojimas",
                _ => null
            };

            return targetMethod?.Name switch
            {
                nameof(II18Next.Exists) => translation is not null,
                nameof(II18Next.T) => translation,
                _ => throw new NotSupportedException(targetMethod?.Name)
            };
        }
    }

    private sealed class CapturedConsole(TextWriter output) : SystemConsole
    {
        public override TextWriter Out => output;
    }

    public sealed class RootCommand
    {
        [Command("open", Description = "commands.open.description", Usage = "%AppName% %CmdPath% <catalog-path>")]
        public void Open(string path)
        {
        }
    }
}

[CollectionDefinition(nameof(CommandDotNetResourcesCollection), DisableParallelization = true)]
public sealed class CommandDotNetResourcesCollection;
