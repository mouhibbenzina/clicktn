using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class AdminPage : ContentPage
{
    private readonly ShopService _shop;
    private readonly AnalyticsService _analytics;
    private readonly string[] _tabs = { "conversion", "stats", "products", "categories", "orders", "users", "reviews", "promos" };
    private readonly string[] _labels = { "📊 Conversion", "📈 Stats", "📦 Produits", "🏷 Catégories", "🧾 Commandes", "👥 Utilisateurs", "⭐ Avis", "🎟 Promos" };

    public AdminPage(ShopService shop, AnalyticsService analytics)
    {
        InitializeComponent();
        _shop = shop;
        _analytics = analytics;
        sections.ItemsSource = _labels.Select(Loc.T).ToList();
        sections.SelectedIndex = 0;
        Loc.LanguageChanged += OnLanguageChanged;
        Loc.Apply(this);
    }

    private void OnLanguageChanged()
    {
        var selected = sections.SelectedIndex;
        sections.ItemsSource = _labels.Select(Loc.T).ToList();
        sections.SelectedIndex = selected;
        Build();
        Loc.Apply(this);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_shop.IsAdmin) { await Shell.Current.GoToAsync("login"); return; }
        Build();
        Loc.Apply(this);
    }

    private void OnSection(object sender, EventArgs e) => Build();

    private async void OnReset(object sender, EventArgs e)
    {
        if (!await DisplayAlert(Loc.T("Réinitialiser les stats"), Loc.T("Effacer tout l'historique du funnel ?"), Loc.T("Oui"), Loc.T("Non"))) return;
        _analytics.Reset();
        Build();
    }

    private async void OnShop(object sender, EventArgs e) => await Shell.Current.GoToAsync("//home");

    private void Build()
    {
        content.Children.Clear();
        if (sections.SelectedIndex < 0) return;
        switch (_tabs[sections.SelectedIndex])
        {
            case "conversion": BuildConversion(); break;
            case "stats": BuildStats(); break;
            case "products": BuildProducts(); break;
            case "categories": BuildCategories(); break;
            case "orders": BuildOrders(); break;
            case "users": BuildUsers(); break;
            case "reviews": BuildReviews(); break;
            case "promos": BuildPromos(); break;
        }
    }

    private Border Card(VerticalStackLayout inner)
    {
        var card = new Border { StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 }, Padding = 12, Content = inner };
        card.SetAppThemeColor(Border.BackgroundColorProperty, Colors.White, Color.FromArgb("#22241F"));
        card.SetAppThemeColor(Border.StrokeProperty, Color.FromArgb("#D7DDC9"), Color.FromArgb("#3A4034"));
        return card;
    }

    private void BuildConversion()
    {
        var v = new VerticalStackLayout { Spacing = 8 };
        v.Children.Add(new Label { Text = "Entonnoir de conversion (temps réel)", FontSize = 17, FontAttributes = FontAttributes.Bold });
        v.Children.Add(new Label { Text = "✓ Historique conservé après redémarrage   •   ↺ Stats pour réinitialiser", FontSize = 10, TextColor = Color.FromArgb("#065f46") });
        v.Children.Add(new Label { Text = Loc.T("Taux de conversion global : ") + _analytics.ConversionRate.ToString("0.0") + "%", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#79963C") });
        foreach (var step in _analytics.Funnel())
        {
            var row = new VerticalStackLayout { Spacing = 2 };
            row.Children.Add(new Label { Text = Loc.Fmt("{0}   {1}  ({2:0.0}% du top, {3:0.0}% de l'étape précédente)", step.Step, step.Count, step.PercentFromTop, step.StepRate), FontSize = 11 });
            var bar = new ProgressBar
            {
                Progress = step.PercentFromTop / 100.0,
                ProgressColor = Color.FromArgb("#79963C")
            };
            row.Children.Add(bar);
            v.Children.Add(row);
        }
        v.Children.Add(new Label { Text = "Signaux", FontSize = 14, FontAttributes = FontAttributes.Bold, Margin = new Thickness(0, 8, 0, 0) });
        foreach (var key in new[] { "coupon_applied", "cross_sell_add", "bundle_add", "express_pay_click", "cart_reminder_click", "review_submit" })
            v.Children.Add(new Label { Text = key + " : " + _analytics.Count(key), FontSize = 11, TextColor = Color.FromArgb("#6b7280") });
        content.Children.Add(Card(v));
    }

    private void BuildStats()
    {
        var s = _shop.Stats;
        var v = new VerticalStackLayout { Spacing = 6 };
        v.Children.Add(new Label { Text = Loc.Fmt("Ventes : {0:0.00} DT", s.sales), FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#2563eb") });
        v.Children.Add(new Label { Text = Loc.T("Commandes : ") + s.orders, FontSize = 14 });
        v.Children.Add(new Label { Text = Loc.T("Utilisateurs : ") + s.users, FontSize = 14 });
        v.Children.Add(new Label { Text = Loc.T("Produits : ") + s.products, FontSize = 14 });
        foreach (var st in new[] { "payée", "expédiée", "livrée", "annulée" })
            v.Children.Add(new Label { Text = Loc.T(st) + " : " + _shop.Data.Orders.Count(o => o.Status == st), FontSize = 12, TextColor = Color.FromArgb("#6b7280") });
        content.Children.Add(Card(v));
    }

    private void BuildProducts()
    {
        var name = new Entry { Placeholder = "Nom" };
        var desc = new Entry { Placeholder = "Description" };
        var price = new Entry { Placeholder = "Prix", Keyboard = Keyboard.Numeric };
        var stock = new Entry { Placeholder = "Stock", Keyboard = Keyboard.Numeric };
        var cat = new Picker { ItemsSource = _shop.Data.Categories.Select(c => c.Name).ToList(), SelectedIndex = 0 };
        var save = new Button { Text = "Enregistrer le produit", BackgroundColor = Color.FromArgb("#2563eb"), TextColor = Colors.White };
        save.Clicked += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(name.Text) || !double.TryParse(price.Text, out var p)) return;
            _shop.SaveProduct(new ShopProduct { Name = name.Text, Description = desc.Text ?? "", Price = p, Stock = int.TryParse(stock.Text, out var q) ? q : 0, CategoryId = _shop.Data.Categories.FirstOrDefault(c => c.Name == (string)cat.SelectedItem)?.Id, Icon = "📦" });
            Build();
        };
        var form = new VerticalStackLayout { Spacing = 4 };
        form.Children.Add(name); form.Children.Add(desc); form.Children.Add(price); form.Children.Add(stock); form.Children.Add(cat); form.Children.Add(save);
        content.Children.Add(Card(form));
        foreach (var p in _shop.Data.Products.ToList())
        {
            var row = new HorizontalStackLayout { Spacing = 8, VerticalOptions = LayoutOptions.Center };
            row.Children.Add(new Label { Text = Loc.T(p.Name) + " • " + p.Price.ToString("0.00") + " DT • " + Loc.T("Stock").ToLowerInvariant() + " " + p.Stock, FontSize = 12 });
            var del = new Button { Text = "✕", BackgroundColor = Color.FromArgb("#dc2626"), TextColor = Colors.White, WidthRequest = 40 };
            del.Clicked += (s, e) => { _shop.DeleteProduct(p.Id); Build(); };
            row.Children.Add(del);
            content.Children.Add(Card(new VerticalStackLayout { Children = { row } }));
        }
    }

    private void BuildCategories()
    {
        var e = new Entry { Placeholder = "Nouvelle catégorie" };
        var add = new Button { Text = "Ajouter", BackgroundColor = Color.FromArgb("#2563eb"), TextColor = Colors.White };
        add.Clicked += (s, ev) => { _shop.AddCategory(e.Text ?? ""); Build(); };
        var form = new VerticalStackLayout { Spacing = 4 }; form.Children.Add(e); form.Children.Add(add);
        content.Children.Add(Card(form));
        foreach (var c in _shop.Data.Categories.ToList())
        {
            var row = new HorizontalStackLayout { Spacing = 8 };
            row.Children.Add(new Label { Text = c.Name, FontSize = 13 });
            var del = new Button { Text = "✕", BackgroundColor = Color.FromArgb("#dc2626"), TextColor = Colors.White, WidthRequest = 40 };
            del.Clicked += (s, ev) => { _shop.DeleteCategory(c.Id); Build(); };
            row.Children.Add(del);
            content.Children.Add(Card(new VerticalStackLayout { Children = { row } }));
        }
    }

    private void BuildOrders()
    {
        foreach (var o in _shop.Data.Orders.ToList())
        {
            var picker = new Picker { ItemsSource = new[] { "payée", "expédiée", "livrée", "annulée" }, SelectedItem = o.Status };
            picker.SelectedIndexChanged += (s, e) => { if (picker.SelectedItem is string st) { _shop.SetStatus(o.Id, st); Build(); } };
            var v = new VerticalStackLayout { Spacing = 4 };
            v.Children.Add(new Label { Text = "Commande #" + o.Id + " — " + o.Total.ToString("0.00") + " DT", FontSize = 13, FontAttributes = FontAttributes.Bold });
            v.Children.Add(new Label { Text = Loc.T(o.Method) + " • " + o.Address, FontSize = 11, TextColor = Color.FromArgb("#6b7280") });
            v.Children.Add(picker);
            content.Children.Add(Card(v));
        }
    }

    private void BuildUsers()
    {
        foreach (var u in _shop.Data.Users.Where(u => u.Role == "client").ToList())
        {
            var row = new HorizontalStackLayout { Spacing = 8, VerticalOptions = LayoutOptions.Center };
            var info = new VerticalStackLayout { Spacing = 2 };
            info.Children.Add(new Label { Text = u.Name, FontSize = 13, FontAttributes = FontAttributes.Bold });
            info.Children.Add(new Label { Text = u.Email, FontSize = 11, TextColor = Color.FromArgb("#6b7280") });
            row.Children.Add(info);
            var del = new Button { Text = "Supprimer", BackgroundColor = Color.FromArgb("#dc2626"), TextColor = Colors.White, HeightRequest = 36 };
            del.Clicked += async (s, e) => { if (await DisplayAlert(Loc.T("Confirmation"), Loc.T("Supprimer ") + u.Name + " ?", Loc.T("Oui"), Loc.T("Non"))) { _shop.DeleteUser(u.Id); Build(); } };
            row.Children.Add(del);
            content.Children.Add(Card(new VerticalStackLayout { Children = { row } }));
        }
    }

    private void BuildReviews()
    {
        foreach (var r in _shop.Data.Reviews.ToList())
        {
            var v = new VerticalStackLayout { Spacing = 4 };
            v.Children.Add(new Label { Text = "★" + r.Rating + " — " + r.Comment, FontSize = 12 });
            v.Children.Add(new Label { Text = r.User + " • " + (r.Approved ? "Publié" : "En attente"), FontSize = 11, TextColor = Color.FromArgb("#6b7280") });
            var mod = new Button { Text = r.Approved ? "Dépublier" : "Approuver" };
            mod.Clicked += (s, e) => { _shop.ModerateReview(r.Id); Build(); };
            var del = new Button { Text = "Supprimer", BackgroundColor = Color.FromArgb("#dc2626"), TextColor = Colors.White };
            del.Clicked += (s, e) => { _shop.DeleteReview(r.Id); Build(); };
            var row = new HorizontalStackLayout { Spacing = 6 }; row.Children.Add(mod); row.Children.Add(del);
            v.Children.Add(row);
            content.Children.Add(Card(v));
        }
    }

    private void BuildPromos()
    {
        var code = new Entry { Placeholder = "Code" };
        var disc = new Entry { Placeholder = "Réduction %", Keyboard = Keyboard.Numeric };
        var add = new Button { Text = "Ajouter", BackgroundColor = Color.FromArgb("#2563eb"), TextColor = Colors.White };
        add.Clicked += (s, e) => { if (double.TryParse(disc.Text, out var d)) { _shop.AddPromo(code.Text ?? "", d); Build(); } };
        var form = new VerticalStackLayout { Spacing = 4 }; form.Children.Add(code); form.Children.Add(disc); form.Children.Add(add);
        content.Children.Add(Card(form));
        foreach (var p in _shop.Data.Promos.ToList())
        {
            var row = new HorizontalStackLayout { Spacing = 8 };
            row.Children.Add(new Label { Text = p.Code + " (-" + p.Discount + "%)", FontSize = 13 });
            var del = new Button { Text = "✕", BackgroundColor = Color.FromArgb("#dc2626"), TextColor = Colors.White, WidthRequest = 40 };
            del.Clicked += (s, e) => { _shop.DeletePromo(p.Id); Build(); };
            row.Children.Add(del);
            content.Children.Add(Card(new VerticalStackLayout { Children = { row } }));
        }
    }
}


