using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class ResetPage : ContentPage
{
    private readonly ShopService _shop;
    public ResetPage(ShopService shop)
    {
        InitializeComponent();
        _shop = shop;
        Loc.LanguageChanged += () => Loc.Apply(this);
        Loc.Apply(this);
    }

    private void OnSend(object sender, EventArgs e)
    {
        if (_shop.Data.Users.Any(u => u.Email == email.Text)) { box.IsVisible = true; msg.Text = Loc.T("Lien envoyé"); }
        else msg.Text = Loc.T("Email inconnu");
    }

    private async void OnConfirm(object sender, EventArgs e)
    {
        if (_shop.ResetPassword(email.Text ?? "", password.Text ?? ""))
        {
            try { await Shell.Current.GoToAsync(".."); }
            catch { await Shell.Current.GoToAsync("//home"); }
        }
        else msg.Text = Loc.T(_shop.LastError ?? "Erreur");
    }
}
