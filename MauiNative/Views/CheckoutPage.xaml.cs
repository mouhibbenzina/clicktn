using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class CheckoutPage : ContentPage
{
    private readonly ShopService _shop;
    private readonly AnalyticsService _analytics;
    private bool _cash;
    private string _shipping = "standard";

    public CheckoutPage(ShopService shop, AnalyticsService analytics)
    {
        InitializeComponent();
        _shop = shop;
        _analytics = analytics;
        UpdateMethod();
        UpdateTotal();
        couponHint.Text = string.IsNullOrWhiteSpace(_shop.ActivePromo)
            ? Loc.T("Ajoutez le code DCYBAGA dans le panier")
            : Loc.T("Code actif : ") + _shop.ActivePromo;
        RefreshAddresses(true);
        _analytics.Track("checkout_view", _shop.Subtotal.ToString("0.00") + " DT");
        Loc.LanguageChanged += OnLanguageChanged;
        Loc.Apply(this);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshAddresses(false);
        Loc.Apply(this);
    }

    private void RefreshAddresses(bool force)
    {
        var addresses = _shop.MyAddresses;
        var items = addresses.Select(ShopService.FormatAddress).ToList();
        addressPicker.ItemsSource = items;
        if (items.Count == 0)
        {
            addressPicker.SelectedIndex = -1;
            if (force || string.IsNullOrWhiteSpace(address.Text)) address.Text = "";
            return;
        }

        var selected = addressPicker.SelectedIndex;
        if (selected < 0 || selected >= items.Count) selected = 0;
        addressPicker.SelectedIndex = selected;

        var current = address.Text;
        var knownIndex = items.IndexOf(current);
        if (force || string.IsNullOrWhiteSpace(current) || knownIndex >= 0)
            address.Text = items[selected];
        else
            address.Text = current; // keep a manually typed address
    }

    private void OnLanguageChanged()
    {
        UpdateTotal();
        couponHint.Text = string.IsNullOrWhiteSpace(_shop.ActivePromo)
            ? Loc.T("Ajoutez le code DCYBAGA dans le panier")
            : Loc.T("Code actif : ") + _shop.ActivePromo;
        RefreshAddresses(false);
        Loc.Apply(this);
    }

    private void OnAddressPicked(object sender, EventArgs e)
    {
        if (addressPicker.SelectedIndex < 0) return;
        var addresses = _shop.MyAddresses;
        if (addressPicker.SelectedIndex < addresses.Count)
            address.Text = ShopService.FormatAddress(addresses[addressPicker.SelectedIndex]);
    }

    private async void OnManageAddresses(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("addresses");

    private void UpdateMethod()
    {
        cardBtn.BackgroundColor = _cash ? Color.FromArgb("#E3F3BA") : Color.FromArgb("#111111");
        cardBtn.TextColor = _cash ? Color.FromArgb("#111111") : Colors.White;
        cashBtn.BackgroundColor = _cash ? Color.FromArgb("#111111") : Color.FromArgb("#E3F3BA");
        cashBtn.TextColor = _cash ? Colors.White : Color.FromArgb("#111111");
        cardFields.IsVisible = !_cash;
    }

    private void UpdateTotal()
    {
        var ship = _shipping == "express" ? 30.59 : _shop.ShippingCost();
        total.Text = Loc.T("Total à payer : ") + Math.Max(0, _shop.Subtotal + ship - _shop.PromoValue(_shop.ActivePromo, _shop.Subtotal)).ToString("0.00") + " DT";
        shipNote.Text = Loc.T(ship == 0 ? "✓ Livraison offerte débloquée" : (_shipping == "express" ? "Livraison express — demain avant 13h" : "Livraison estimée sous 3-5 jours"));
    }

    private void OnShipping(object sender, EventArgs e)
    {
        _shipping = shipping.SelectedIndex == 1 ? "express" : "standard";
        UpdateTotal();
    }
    private void OnCard(object sender, EventArgs e) { _cash = false; UpdateMethod(); }
    private void OnCash(object sender, EventArgs e) { _cash = true; UpdateMethod(); }

    private async void OnPay(object sender, EventArgs e)
    {
        if (!_cash && string.IsNullOrWhiteSpace(cardNumber.Text)) { msg.Text = Loc.T("Numéro de carte requis"); return; }
        busy.IsVisible = true; busy.IsRunning = true; payBtn.IsEnabled = false;
        cardToken.Text = Loc.T("Jeton sécurisé : ") + "tok_" + Guid.NewGuid().ToString("N")[..10];
        bool threeDs = await DisplayAlert("3D Secure", Loc.T("Confirmer le paiement sécurisé ?"), Loc.T("Confirmer"), Loc.T("Annuler"));
        if (!threeDs) { msg.Text = Loc.T("Paiement annulé"); }
        else await Complete("carte");
        busy.IsRunning = false; busy.IsVisible = false; payBtn.IsEnabled = true;
    }

    private async void OnExpressGoogle(object sender, EventArgs e) => await Express("DinarPay");
    private async void OnExpressApple(object sender, EventArgs e) => await Express("ClickTN Pay");

    private async Task Express(string provider)
    {
        if (!_shop.IsLogged) { await Shell.Current.GoToAsync("login"); return; }
        var ok = await DisplayAlert(provider, Loc.T("Payer en un seul geste avec ") + provider + " ?", Loc.T("Payer"), Loc.T("Annuler"));
        if (!ok) return;
        _analytics.Track("express_pay_click", provider);
        cardToken.Text = provider + " token: tok_" + Guid.NewGuid().ToString("N")[..10];
        await Complete(provider);
    }

    private async Task Complete(string method)
    {
        if (string.IsNullOrWhiteSpace(address.Text)) { msg.Text = Loc.T("Adresse de livraison requise"); return; }
        var o = _shop.Checkout(address.Text ?? "", _cash, _shop.ActivePromo, _shop.ActiveDiscount, _shipping);
        if (o is null) { msg.Text = _shop.LastError ?? "Erreur"; return; }
        _analytics.Track("purchase", "#" + o.Id + " " + o.Total.ToString("0.00") + " DT " + method);
        _ = _shop.SaveOrderCloud(o);
        _shop.ActiveDiscount = 0; _shop.ActivePromo = null;
        couponHint.Text = Loc.T("Code appliqué à cette commande");
        await DisplayAlert(Loc.T("Commande confirmée ✓"),
            Loc.T("Commande #") + o.Id + " — " + o.Total.ToString("0.00") + " DT\n" + o.Items.Count + Loc.T(" article(s)") + "\n" + Loc.T("Facture disponible dans vos commandes."),
            Loc.T("Suivre ma commande"));
        await Shell.Current.GoToAsync("//orders");
    }
}
