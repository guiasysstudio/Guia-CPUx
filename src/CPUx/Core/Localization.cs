using System.Globalization;
using System.Resources;
using System.Windows.Markup;
namespace CPUx.Core;
public static class Localization
{
    private static readonly ResourceManager Resources = new("CPUx.Localization.Strings", typeof(Localization).Assembly);
    public static CultureInfo Culture { get; private set; } = CultureInfo.GetCultureInfo("en-US");
    public static void Initialize(string language)
    {
        var requested = language == "auto" ? CultureInfo.CurrentUICulture.Name : language;
        Culture = CultureInfo.GetCultureInfo(requested.StartsWith("pt", StringComparison.OrdinalIgnoreCase) ? "pt-BR" : requested.StartsWith("es", StringComparison.OrdinalIgnoreCase) ? "es-ES" : "en-US");
    }
    public static string Get(string key) => Resources.GetString(key, Culture) ?? key;
}
[MarkupExtensionReturnType(typeof(string))]
public sealed class LocExtension : MarkupExtension
{
    public LocExtension(string key) { Key = key; }
    public string Key { get; }
    public override object ProvideValue(IServiceProvider serviceProvider) => Localization.Get(Key);
}
