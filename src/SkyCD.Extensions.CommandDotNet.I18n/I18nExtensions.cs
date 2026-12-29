using System;
using CommandDotNet;

namespace SkyCD.Extensions.CommandDotNet.I18n;

public static class I18nExtensions
{
    /// <summary>
    /// Connects command attribute keys and framework resource keys to the application's i18n provider.
    /// Return null for a missing key to retain the default text.
    /// </summary>
    public static AppRunner UseI18n(
        this AppRunner runner,
        Func<string, string?> translate,
        Func<string, string?>? translateFramework = null)
    {
        ArgumentNullException.ThrowIfNull(runner);
        ArgumentNullException.ThrowIfNull(translate);

        runner.AppSettings.Localization.Localize = translate;
        runner.AppSettings.Localization.UseMemberNamesAsKeys = true;
        Resources.A = new ResourcesProxy(translateFramework ?? translate, memberNameAsKey: true);
        return runner;
    }
}
