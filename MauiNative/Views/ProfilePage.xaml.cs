using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class ProfilePage : ContentPage
{
    private readonly ShopService _shop;
    private readonly AppSettings _settings;
    private readonly Views.PhoneVerificationPage _verifyPage;

    // Only languages with a complete in-app translation are offered.
    private static readonly string[] LanguageCodes = { "fr", "en" };
    private static readonly string[] LanguageNames = { "Français", "English" };

    public ProfilePage(ShopService shop, AppSettings settings, Views.PhoneVerificationPage verifyPage)
    {
        InitializeComponent();
        _shop = shop;
        _settings = settings;
        _verifyPage = verifyPage;

        lang.ItemsSource = LanguageNames;
        var saved = Array.IndexOf(LanguageCodes, Loc.Language);
        lang.SelectedIndex = saved >= 0 ? saved : 0;
        Loc.LanguageChanged += OnLanguageChanged;
        UpdateThemeButton();
        Refresh();
        Loc.Apply(this);
    }

    private void UpdateThemeButton()
    {
        themeBtn.Text = _settings.DarkMode ? "☀" : "☾";
    }

    private void Refresh()
    {
        bool logged = _shop.IsLogged;
        profileCard.IsVisible = logged;
        actionsCard.IsVisible = logged;
        avatar.Text = logged ? _shop.CurrentUser!.Name[0].ToString().ToUpperInvariant() : "";
        name.Text = logged ? _shop.CurrentUser!.Name : "";
        email.Text = logged ? _shop.CurrentUser!.Email : "";
        phone.Text = logged && !string.IsNullOrWhiteSpace(_shop.CurrentUser!.Phone)
            ? "📞 " + _shop.CurrentUser!.Phone + (_shop.CurrentUser!.PhoneVerified ? Loc.T("  ✓ vérifié") : "")
            : "";
        verifyPhoneBtn.IsVisible = logged && !_shop.CurrentUser!.PhoneVerified;
        verifyPhoneBtn.Text = Loc.T(_shop.CurrentUser?.PhoneVerified == true ? "✓ Téléphone vérifié" : "📱 Vérifier le téléphone");
        loginBtn.IsVisible = !logged;
        logoutBtn.IsVisible = logged;
        adminBtn.IsVisible = _shop.IsAdmin;
        settingsMsg.Text = Loc.T(_settings.DarkMode ? "Mode sombre activé" : "Mode jour activé");
    }

    private void OnLanguageChanged()
    {
        var saved = Array.IndexOf(LanguageCodes, Loc.Language);
        if (saved >= 0 && lang.SelectedIndex != saved) lang.SelectedIndex = saved;
        Refresh();
        Loc.Apply(this);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
        Loc.Apply(this);
    }

    private void OnTheme(object sender, EventArgs e)
    {
        _settings.DarkMode = !_settings.DarkMode;
        UpdateThemeButton();
        settingsMsg.Text = Loc.T(_settings.DarkMode ? "Mode sombre activé" : "Mode jour activé");
    }

    private void OnLang(object sender, EventArgs e)
    {
        if (lang.SelectedIndex < 0 || lang.SelectedIndex >= LanguageCodes.Length) return;
        _settings.Language = LanguageCodes[lang.SelectedIndex];
        OnLanguageChanged();
    }

    private async void OnEdit(object sender, EventArgs e) => await Shell.Current.GoToAsync("profileEdit");

    private async void OnVerifyPhone(object sender, EventArgs e)
    {
        if (!_shop.IsLogged) { await Shell.Current.GoToAsync("login"); return; }
        await Navigation.PushModalAsync(_verifyPage);
    }
    private async void OnAddresses(object sender, EventArgs e) => await Shell.Current.GoToAsync("addresses");
    private async void OnLogin(object sender, EventArgs e) => await Shell.Current.GoToAsync("login");
    private async void OnFavorites(object sender, EventArgs e) => await Shell.Current.GoToAsync("favorites");
    private async void OnAdmin(object sender, EventArgs e) => await Shell.Current.GoToAsync("//admin");
    private async void OnLogout(object sender, EventArgs e) { _shop.Logout(); Refresh(); await Shell.Current.GoToAsync("//home"); }
}
