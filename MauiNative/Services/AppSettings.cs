using System.Text.Json;

namespace ShopMobileMaui.Services;

public class AppSettings
{
    private const string BaseKey = "api_base", ApiKey = "use_api", ThemeKey = "dark", FlagKey = "flags";

    public string ApiBaseUrl
    {
        get => Preferences.Get(BaseKey, "http://10.0.2.2:5080/api/");
        set => Preferences.Set(BaseKey, value);
    }
    public bool UseApi
    {
        get => Preferences.Get(ApiKey, false);
        set => Preferences.Set(ApiKey, value);
    }
    public bool DarkMode
    {
        get => Preferences.Get(ThemeKey, false);
        set { Preferences.Set(ThemeKey, value); if (Application.Current is not null) Application.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light; }
    }
    public string Language
    {
        get => Loc.Language;
        set => Loc.Language = value;
    }
    public bool Feature(string name, bool fallback = true)
    {
        var json = Preferences.Get(FlagKey, "{}");
        try { return JsonSerializer.Deserialize<Dictionary<string, bool>>(json)?.GetValueOrDefault(name, fallback) ?? fallback; }
        catch { return fallback; }
    }
    public void SetFeatures(Dictionary<string, bool> flags) => Preferences.Set(FlagKey, JsonSerializer.Serialize(flags));
}
