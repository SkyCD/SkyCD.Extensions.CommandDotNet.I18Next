using System.IO;
using global::CommandDotNet;
using global::CommandDotNet.Rendering;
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
            var runner = new AppRunner<RootCommand>()
                .UseI18n(
                    key => key == "commands.open.description" ? "Atverti katalogą" : null,
                    key => key == "Help_Usage" ? "Naudojimas" : null)
                .Configure(config => config.Console = new CapturedConsole(output));

            Assert.Equal(0, runner.Run("open", "--help"));
            Assert.Contains("Atverti katalogą", output.ToString());
            Assert.Contains("Naudojimas", output.ToString());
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
