using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

[QueryProperty(nameof(ProductId), "Id")]
public partial class ProductDetailPage : ContentPage
{
    private readonly ShopService _shop;
    private readonly AnalyticsService _analytics;
    private int _id, _qty = 1;
    public List<string> Ratings { get; } = new() { "★", "★★", "★★★", "★★★★", "★★★★★" };

    public int ProductId { get => _id; set { _id = value; Load(); } }

    public ProductDetailPage(ShopService shop, AnalyticsService analytics)
    {
        InitializeComponent();
        _shop = shop;
        _analytics = analytics;
        ratingPicker.ItemsSource = Ratings;
        BindingContext = this;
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
        var p = _shop.Product(_id);
        if (p is null) return;
        _shop.MarkViewed(_id);
        _analytics.Track("product_view", p.Name);
        name.Text = Loc.T(p.Name);
        price.Text = p.Price.ToString("0.00") + " DT";
        barPrice.Text = price.Text;
        rating.Text = "★ " + p.Rating.ToString("0.0") + Loc.Fmt(" ({0} avis vérifiés)", _shop.ReviewTotal(p.Id));
        desc.Text = Loc.T(p.Description);
        viewers.Text = "🔥 " + ShopService.Viewers(p.Id) + " " + Loc.T("personnes regardent");
        sold.Text = "✓ " + _shop.SoldCount(p.Id) + " " + Loc.T("vendus");
        stock.Text = p.Stock > 0 ? Loc.T("En stock : ") + p.Stock : Loc.T("Rupture de stock");
        stock.TextColor = p.Stock > 0 ? Color.FromArgb("#065f46") : Color.FromArgb("#991b1b");
        urgency.Text = p.Stock is > 0 and <= 10
            ? Loc.T("⚠ Plus que ") + p.Stock + Loc.T(" en stock — vente rapide")
            : "";
        delivery.Text = _shop.Subtotal >= ShopService.FreeShippingThreshold
            ? Loc.T("✓ Livraison offerte — livré demain")
            : Loc.T("Livraison offerte dès ") + ShopService.FreeShippingThreshold.ToString("0.00") + " DT";
        var imgs = p.Images.Count > 0 ? p.Images : new List<string> { p.Image };
        gallery.ItemsSource = imgs;
        indicator.ItemsSource = imgs;
        sizePicker.ItemsSource = p.Sizes.Count > 0 ? p.Sizes.Select(Loc.T).ToList() : new List<string> { Loc.T("Standard") };
        colorPicker.ItemsSource = p.Colors.Count > 0 ? p.Colors.Select(Loc.T).ToList() : new List<string> { Loc.T("Noir") };
        sizePicker.SelectedIndex = 0; colorPicker.SelectedIndex = 0;
        var approved = _shop.ReviewsFor(p.Id);
        reviewSummary.Text = approved.Count > 0
            ? "★★★★★ " + approved.Count(r => r.Rating == 5) + "   ★★★★ " + approved.Count(r => r.Rating == 4) + "   • " + Loc.T("98% recommandent")
            : "";
        reviews.Text = string.Join("\n", approved.Select(r => "★" + r.Rating + " " + r.User + " : " + r.Comment));
        favBtn.Text = Loc.T(_shop.IsFavorite(p.Id) ? "Retirer des favoris" : "Ajouter aux favoris");
        favIcon.Text = _shop.IsFavorite(p.Id) ? "♥" : "♡";
        recommend.ItemsSource = _shop.Recommendations();
        BuildBundle(p);
    }

    private void BuildBundle(ShopProduct main)
    {
        bundle.Children.Clear();
        foreach (var extra in _shop.BoughtTogether(main.Id))
        {
            var card = new Border
            {
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
                Padding = 8, WidthRequest = 150
            };
            card.SetAppThemeColor(Border.BackgroundColorProperty, Color.FromArgb("#FFFFFF"), Color.FromArgb("#22241F"));
            card.SetAppThemeColor(Border.StrokeProperty, Color.FromArgb("#D7DDC9"), Color.FromArgb("#3A4034"));
            var stack = new VerticalStackLayout { Spacing = 2 };
            stack.Children.Add(new Image { Source = extra.Image, HeightRequest = 56, Aspect = Aspect.AspectFit });
            stack.Children.Add(new Label { Text = extra.Name, FontSize = 10, LineBreakMode = LineBreakMode.TailTruncation });
            stack.Children.Add(new Label { Text = extra.Price.ToString("0.00") + " DT", FontSize = 11, FontAttributes = FontAttributes.Bold });
            var add = new Button { Text = Loc.T("+ Ajouter"), FontSize = 10, Padding = new Thickness(8, 2), Style = (Style)Application.Current.Resources["FigmaLimeButton"] };
            var id = extra.Id;
            add.Clicked += (s, e) => AddBundle(id);
            stack.Children.Add(add);
            card.Content = stack;
            bundle.Children.Add(card);
        }
    }

    private async void AddBundle(int id)
    {
        if (!_shop.IsLogged) { await Shell.Current.GoToAsync("login"); return; }
        if (_shop.AddToCart(id)) { msg.Text = Loc.T("Ajouté au panier"); _analytics.Track("bundle_add", id.ToString()); }
        else msg.Text = Loc.T(_shop.LastError ?? "Erreur");
    }

    protected override void OnAppearing() { base.OnAppearing(); Load(); Loc.Apply(this); }
    private async void OnBack(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
    private void OnFavIcon(object sender, EventArgs e) => OnFav(sender, e);
    private void OnMinus(object sender, EventArgs e) { if (_qty > 1) { _qty--; qty.Text = _qty.ToString(); } }
    private void OnPlus(object sender, EventArgs e)
    {
        var stock = _shop.Product(_id)?.Stock ?? 0;
        if (_qty >= stock) { msg.Text = Loc.T("Stock maximum atteint"); return; }
        _qty++; qty.Text = _qty.ToString();
    }

    private async void OnAdd(object sender, EventArgs e)
    {
        if (!_shop.IsLogged) { await Shell.Current.GoToAsync("login"); return; }
        var size = sizePicker.SelectedItem?.ToString() ?? "";
        var color = colorPicker.SelectedItem?.ToString() ?? "";
        bool ok = true;
        for (int i = 0; i < _qty; i++) if (!_shop.AddToCart(_id, size, color)) { ok = false; break; }
        msg.Text = ok ? Loc.T("Ajouté au panier") : Loc.T(_shop.LastError ?? "Erreur");
        _analytics.Track("add_to_cart", _id + " x" + _qty);
    }

    private async void OnFav(object sender, EventArgs e)
    {
        if (!_shop.IsLogged) { await Shell.Current.GoToAsync("login"); return; }
        _shop.ToggleFavorite(_id); Load();
    }

    private async void OnReview(object sender, EventArgs e)
    {
        if (!_shop.IsLogged) { await Shell.Current.GoToAsync("login"); return; }
        if (string.IsNullOrWhiteSpace(comment.Text)) return;
        _shop.AddReview(_id, ratingPicker.SelectedIndex + 1, comment.Text);
        _analytics.Track("review_submit", _id.ToString());
        comment.Text = ""; msg.Text = Loc.T("Avis envoyé pour modération"); Load();
    }

    private async void OnRecommended(object sender, SelectionChangedEventArgs e)
    {
        if (recommend.SelectedItem is ShopProduct p) { recommend.SelectedItem = null; await Shell.Current.GoToAsync($"product?Id={p.Id}"); }
    }
}
