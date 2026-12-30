using System;
using CommandDotNet;
using I18Next.Net;

namespace SkyCD.Extensions.CommandDotNet.I18Next;

public static class I18NextExtensions
{
    /// <summary>Uses the provided I18Next instance for command text and framework resource keys.</summary>
    public static AppRunner UseI18n(this AppRunner runner, II18Next i18n) =>
        UseI18n(runner, i18n, static key => key);

    /// <summary>Maps CommandDotNet keys to catalog keys before looking them up in I18Next.</summary>
    public static AppRunner UseI18n(this AppRunner runner, II18Next i18n, Func<string, string> mapKey)
    {
        ArgumentNullException.ThrowIfNull(runner);
        ArgumentNullException.ThrowIfNull(i18n);
        ArgumentNullException.ThrowIfNull(mapKey);

        string? Translate(string key)
        {
            var catalogKey = mapKey(key);
            return i18n.Exists(catalogKey) ? i18n.T(catalogKey) : null;
        }

        runner.AppSettings.Localization.Localize = key => string.IsNullOrWhiteSpace(key) ? key : Translate(key) ?? key;
        runner.AppSettings.Localization.UseMemberNamesAsKeys = true;
        Resources.A = new ResourcesProxy(Translate, memberNameAsKey: true);
        return runner;
    }
}
