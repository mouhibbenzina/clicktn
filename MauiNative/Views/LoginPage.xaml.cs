using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class LoginPage : ContentPage
{
    private readonly ShopService _shop;
    public LoginPage(ShopService shop)
    {
        InitializeComponent();
        _shop = shop;
        Loc.LanguageChanged += () => Loc.Apply(this);
        Loc.Apply(this);
    }

    private async void OnLogin(object sender, EventArgs e)
    {
        if (_shop.Login(email.Text ?? "", password.Text ?? ""))
        {
            try { await Shell.Current.GoToAsync(".."); } catch { }
            await Shell.Current.GoToAsync(_shop.IsAdmin ? "//admin" : "//home");
        }
        else msg.Text = Loc.T(_shop.LastError ?? "Erreur");
    }

    private async void OnReset(object sender, EventArgs e) => await Shell.Current.GoToAsync("reset");

    private async void OnGoogle(object sender, EventArgs e)
    {
        msg.Text = "";
        try
        {
            var account = await GoogleAuth.SignInAsync();
            if (account is not null && !string.IsNullOrWhiteSpace(account.Email))
            {
                _shop.GoogleLogin(account.Email, account.Name);
                msg.Text = Loc.T("Connecté avec Google");
                await Shell.Current.GoToAsync(_shop.IsAdmin ? "//admin" : "//home");
                return;
            }
        }
        catch
        {
            msg.Text = Loc.T("Connexion Google impossible");
        }

        if (string.IsNullOrWhiteSpace(msg.Text))
            msg.Text = Loc.T(GoogleAuth.IsConfigured
                ? "Connexion Google annulée"
                : "Configuration Google requise : google-services.json");
    }

    private async void OnRegister(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync(Loc.T("Inscription"), Loc.T("Votre nom"));
        if (string.IsNullOrWhiteSpace(name)) return;
        var mail = await DisplayPromptAsync(Loc.T("Inscription"), Loc.T("Votre email"), initialValue: email.Text);
        if (string.IsNullOrWhiteSpace(mail)) return;
        var pass = await DisplayPromptAsync(Loc.T("Inscription"), Loc.T("Mot de passe"), keyboard: Keyboard.Text);
        if (string.IsNullOrWhiteSpace(pass)) return;
        var phoneNumber = await DisplayPromptAsync(Loc.T("Inscription"), Loc.T("Numéro de téléphone"), keyboard: Keyboard.Telephone);
        if (_shop.Register(name, mail, pass, phoneNumber ?? ""))
        {
            try { await Shell.Current.GoToAsync(".."); } catch { }
            await Shell.Current.GoToAsync("//home");
        }
        else msg.Text = Loc.T(_shop.LastError ?? "Erreur");
    }
}


