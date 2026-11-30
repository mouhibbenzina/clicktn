using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class ProfileEditPage : ContentPage
{
    private readonly ShopService _shop;
    public ProfileEditPage(ShopService shop)
    {
        InitializeComponent();
        _shop = shop;
        name.Text = _shop.CurrentUser?.Name ?? "";
        email.Text = _shop.CurrentUser?.Email ?? "";
        phone.Text = _shop.CurrentUser?.Phone ?? "";
        Loc.LanguageChanged += () => Loc.Apply(this);
        Loc.Apply(this);
    }

    private async void OnSave(object sender, EventArgs e)
    {
        if (_shop.UpdateProfile(name.Text ?? "", email.Text ?? "", string.IsNullOrWhiteSpace(password.Text) ? null : password.Text, phone.Text ?? ""))
            await Shell.Current.GoToAsync("//profile");
        else msg.Text = Loc.T(_shop.LastError ?? "Erreur");
    }
}
