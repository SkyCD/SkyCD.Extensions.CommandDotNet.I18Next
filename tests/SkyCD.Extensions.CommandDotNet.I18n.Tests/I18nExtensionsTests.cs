using System.IO;
using global::CommandDotNet;
using global::CommandDotNet.Rendering;
using I18Next.Net;
using I18Next.Net.Backends;
using I18Next.Net.Plugins;
using SkyCD.Extensions.CommandDotNet.I18n;
using Xunit;

namespace SkyCD.Extensions.CommandDotNet.I18n.Tests;

[Collection(nameof(CommandDotNetResourcesCollection))]
public sealed class I18nExtensionsTests
{
    [Fact]
    public void Help_LocalizesAttributeDescriptionsAndFrameworkHeadings()
    {
        using var output = new StringWriter();
        var previousResources = Resources.A;
        try
        {
            var backend = new InMemoryBackend();
            backend.AddTranslation("lt", "translation", "commands.open.description", "Atverti katalogą");
            backend.AddTranslation("lt", "translation", "Help_Usage", "Naudojimas");
            var i18n = new I18NextNet(backend, new DefaultTranslator(backend)) { Language = "lt" };

            var runner = new AppRunner<RootCommand>()
                .UseI18n(i18n)
                .Configure(config => config.Console = new CapturedConsole(output));

            Assert.Equal(0, runner.Run("open", "--help"));
            Assert.Contains("Atverti katalogą", output.ToString());
            Assert.Contains("Naudojimas", output.ToString());
            Assert.Equal(new Resources().Help_Options, Resources.A.Help_Options);
        }
        finally
        {
            Resources.A = previousResources;
        }
    }

    private sealed class CapturedConsole(TextWriter output) : SystemConsole
    {
        public override TextWriter Out => output;
    }

    public sealed class RootCommand
    {
        [Command("open", Description = "commands.open.description")]
        public void Open(string path)
        {
        }
    }
}

[CollectionDefinition(nameof(CommandDotNetResourcesCollection), DisableParallelization = true)]
public sealed class CommandDotNetResourcesCollection;
