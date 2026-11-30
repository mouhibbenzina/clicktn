using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class PhoneVerificationPage : ContentPage
{
    private readonly ShopService _shop;

    public PhoneVerificationPage(ShopService shop)
    {
        InitializeComponent();
        _shop = shop;
        phone.Text = string.IsNullOrWhiteSpace(_shop.CurrentUser?.Phone) ? "+216 " : _shop.CurrentUser!.Phone;
        Loc.LanguageChanged += () => Loc.Apply(this);
        Loc.Apply(this);
    }

    private void Busy(bool value)
    {
        busy.IsVisible = value;
        busy.IsRunning = value;
        sendBtn.IsEnabled = !value;
        verifyBtn.IsEnabled = !value && !string.IsNullOrWhiteSpace(code.Text);
    }

    private async void OnSend(object sender, EventArgs e)
    {
        status.Text = "";
        Busy(true);
        var result = await PhoneAuth.SendCodeAsync(phone.Text ?? "");
        Busy(false);
        if (!result.Success)
        {
            status.Text = Loc.T(result.Error ?? "Échec de l'envoi");
            return;
        }
        if (result.Error == "code_sent")
        {
            code.IsEnabled = true;
            verifyBtn.IsEnabled = true;
            status.Text = Loc.T("✓ Code envoyé par SMS");
            status.TextColor = Color.FromArgb("#065f46");
        }
    }

    private async void OnVerify(object sender, EventArgs e)
    {
        status.Text = "";
        Busy(true);
        var result = await PhoneAuth.VerifyAsync(code.Text ?? "");
        Busy(false);
        if (!result.Success)
        {
            status.Text = Loc.T(result.Error ?? "Code invalide");
            status.TextColor = Color.FromArgb("#991b1b");
            return;
        }
        _shop.MarkPhoneVerified(result.Phone!);
        await DisplayAlert(Loc.T("Téléphone vérifié ✓"), Loc.T("Votre numéro a été confirmé par SMS."), "OK");
        await Navigation.PopModalAsync();
    }

    private async void OnBack(object sender, EventArgs e) => await Navigation.PopModalAsync();
}
