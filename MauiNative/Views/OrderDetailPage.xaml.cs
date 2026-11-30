using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

[QueryProperty(nameof(OrderId), "Id")]
public partial class OrderDetailPage : ContentPage
{
    private readonly ShopService _shop;
    private readonly AnalyticsService _analytics;
    private int _id;
    private int _firstProduct;
    private bool _unauthorized;

    public int OrderId { get => _id; set { _id = value; Load(); } }

    public OrderDetailPage(ShopService shop, AnalyticsService analytics)
    {
        InitializeComponent();
        _shop = shop;
        _analytics = analytics;
        Loc.LanguageChanged += OnLanguageChanged;
        Loc.Apply(this);
    }

    private void OnLanguageChanged()
    {
        Load();
        Loc.Apply(this);
    }

    private void Load()
    {
        var o = _shop.MyOrder(_id);
        if (o is null)
        {
            _unauthorized = true;
            head.Text = Loc.T("Commande indisponible");
            eta.Text = Loc.T("Vous n'avez pas accès à cette commande.");
            timeline.Text = "";
            items.Children.Clear();
            reorderBtn.IsVisible = reviewBtn.IsVisible = cancelBtn.IsVisible = returnBtn.IsVisible = invoiceBtn.IsVisible = false;
            return;
        }
        _unauthorized = false;
        invoiceBtn.IsVisible = true;
        head.Text = Loc.T("Commande #") + o.Id + " — " + Loc.T(o.Status) + " — " + o.Total.ToString("0.00") + " DT";
        eta.Text = Loc.T(o.Status switch
        {
            "livrée" => "✓ Livrée — merci pour votre confiance",
            "expédiée" => "🚚 En route — livraison prévue demain",
            "annulée" => "Commande annulée — stock restitué",
            _ => "⚡ Préparation en cours — expédition sous 24h"
        });
        var flow = new[] { "payée", "expédiée", "livrée" };
        int idx = Array.IndexOf(flow, o.Status);
        timeline.Text = string.Join("\n", flow.Select((s, i) => (i <= idx ? "● " : "○ ") + Loc.T(s)))
            + (o.Status == "annulée" ? "\n● " + Loc.T("annulée") : "");

        items.Children.Clear();
        foreach (var it in o.Items)
        {
            var label = new Label
            {
                Text = it.Name + " × " + it.Qty + " — " + (it.Price * it.Qty).ToString("0.00") + " DT",
                FontSize = 12
            };
            label.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#111111"), Color.FromArgb("#F6F8F3"));
            items.Children.Add(label);
            if (_firstProduct == 0) _firstProduct = it.ProductId;
        }
        items.Children.Add(new Label { Text = Loc.T("Paiement : ") + o.Method, FontSize = 11, TextColor = Color.FromArgb("#757C6F") });
        items.Children.Add(new Label { Text = Loc.T("Livraison à : ") + o.Address, FontSize = 11, TextColor = Color.FromArgb("#757C6F") });
        if (!string.IsNullOrEmpty(o.ReturnStatus))
            items.Children.Add(new Label { Text = Loc.T("Retour : ") + o.ReturnStatus, FontSize = 11, TextColor = Color.FromArgb("#B42318") });

        cancelBtn.IsVisible = o.Status is "payée" or "expédiée";
        returnBtn.IsVisible = o.Status == "livrée" && string.IsNullOrEmpty(o.ReturnStatus);
        reviewBtn.IsVisible = o.Status == "livrée";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _firstProduct = 0;
        Load();
        Loc.Apply(this);
        if (_unauthorized)
        {
            await DisplayAlert(Loc.T("Commande indisponible"), Loc.T("Cette commande appartient à un autre client."), "OK");
            await Shell.Current.GoToAsync("//orders");
        }
    }

    private async void OnReorder(object sender, EventArgs e)
    {
        if (_unauthorized || _shop.MyOrder(_id) is null) return;
        if (_shop.Reorder(_id)) { _analytics.Track("reorder", "#" + _id); await DisplayAlert(Loc.T("Panier mis à jour"), Loc.T("Vos articles ont été rajoutés au panier."), Loc.T("Voir le panier")); await Shell.Current.GoToAsync("//cart"); }
        else await DisplayAlert(Loc.T("Stock"), Loc.T(_shop.LastError ?? "Stock insuffisant"), "OK");
    }

    private async void OnReview(object sender, EventArgs e)
    {
        if (_unauthorized || _shop.MyOrder(_id) is null) return;
        _analytics.Track("review_prompt", "#" + _id);
        if (_firstProduct > 0) await Shell.Current.GoToAsync($"product?Id={_firstProduct}");
    }

    private void OnCancel(object sender, EventArgs e) { if (_unauthorized || _shop.MyOrder(_id) is null) return; _shop.CancelOrder(_id); Load(); }
    private async void OnReturn(object sender, EventArgs e)
    {
        if (_unauthorized || _shop.MyOrder(_id) is null) return;
        var reason = await DisplayPromptAsync(Loc.T("Retour"), Loc.T("Motif du retour"));
        if (string.IsNullOrWhiteSpace(reason)) return;
        _shop.RequestReturn(_id, reason); Load();
    }
    private async void OnInvoice(object sender, EventArgs e)
    {
        if (_unauthorized || _shop.MyOrder(_id) is null) return;
        var html = _shop.InvoiceHtml(_id);
        var file = Path.Combine(FileSystem.CacheDirectory, "facture_" + _id + ".html");
        File.WriteAllText(file, html);
        await Launcher.OpenAsync(new OpenFileRequest { File = new ReadOnlyFile(file) });
    }
}
