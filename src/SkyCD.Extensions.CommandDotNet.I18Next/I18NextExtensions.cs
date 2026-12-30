using System;
using CommandDotNet;
using I18Next.Net;

namespace SkyCD.Extensions.CommandDotNet.I18Next;

public static class I18NextExtensions
{
    /// <summary>Uses the provided I18Next instance for command text and framework resource keys.</summary>
    public static AppRunner UseI18n(this AppRunner runner, II18Next i18n)
    {
        ArgumentNullException.ThrowIfNull(runner);
        ArgumentNullException.ThrowIfNull(i18n);

        string? Translate(string key) => i18n.Exists(key) ? i18n.T(key) : null;

        runner.AppSettings.Localization.Localize = key => string.IsNullOrWhiteSpace(key) ? key : Translate(key) ?? key;
        runner.AppSettings.Localization.UseMemberNamesAsKeys = true;
        Resources.A = new ResourcesProxy(Translate, memberNameAsKey: true);
        return runner;
    }
}
