using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class CartPage : ContentPage
{
    private readonly ShopService _shop;
    private readonly AnalyticsService _analytics;

    public CartPage(ShopService shop, AnalyticsService analytics)
    {
        InitializeComponent();
        _shop = shop;
        _analytics = analytics;
        promo.Text = _shop.ActivePromo ?? "DCYBAGA";
        Refresh();
        Loc.LanguageChanged += OnLanguageChanged;
        Loc.Apply(this);
    }

    private void OnLanguageChanged()
    {
        Refresh();
        Loc.Apply(this);
    }

    private void Refresh()
    {
        cv.ItemsSource = _shop.Data.Cart.Select(c =>
        {
            var p = _shop.Product(c.ProductId);
            return new
            {
                c.Id,
                Name = p?.Name ?? "",
                Image = p?.Image ?? "bx.png",
                c.Qty,
                Price = p?.Price ?? 0,
                LineTotal = (p?.Price ?? 0) * c.Qty,
                Scarcity = p is null ? "" : (p.Stock <= 5
                    ? Loc.T("⚠ Plus que ") + p.Stock + Loc.T(" en stock")
                    : Loc.T("✓ En stock"))
            };
        }).ToList();

        var sub = _shop.Subtotal;
        var ship = _shop.ShippingCost();
        var saved = _shop.PromoValue(_shop.ActivePromo, sub);
        subtotal.Text = Loc.T("Sous-total : ") + sub.ToString("0.00") + " DT";
        shippingCost.Text = Loc.T("Livraison : ") + (ship == 0 ? Loc.T("Offerte 🎉") : ship.ToString("0.00") + " DT");
        discount.Text = saved > 0 ? Loc.T("Réduction : -") + saved.ToString("0.00") + " DT" : "";
        total.Text = Loc.T("Total : ") + Math.Max(0, sub + ship - saved).ToString("0.00") + " DT";

        var remaining = _shop.FreeShippingRemaining;
        shipBar.Progress = Math.Min(1, sub / ShopService.FreeShippingThreshold);
        shipText.Text = remaining > 0
            ? Loc.Fmt("Encore {0:0.00} DT pour la livraison offerte", remaining)
            : Loc.T("✓ Livraison offerte débloquée");

        BuildCrossSell();
    }

    private void BuildCrossSell()
    {
        crossItems.Children.Clear();
        var first = _shop.Data.Cart.FirstOrDefault();
        var extras = first is null ? new List<ShopProduct>() : _shop.BoughtTogether(first.ProductId);
        var chosen = extras.Where(x => _shop.Data.Cart.All(c => c.ProductId != x.Id)).Take(3).ToList();
        crossSell.IsVisible = chosen.Count > 0;
        foreach (var extra in chosen)
        {
            var card = new Border
            {
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
                Padding = 8, WidthRequest = 132
            };
            card.SetAppThemeColor(Border.BackgroundColorProperty, Color.FromArgb("#F6F8F3"), Color.FromArgb("#151713"));
            card.SetAppThemeColor(Border.StrokeProperty, Color.FromArgb("#D7DDC9"), Color.FromArgb("#3A4034"));
            var stack = new VerticalStackLayout { Spacing = 2 };
            stack.Children.Add(new Image { Source = extra.Image, HeightRequest = 48, Aspect = Aspect.AspectFit });
            stack.Children.Add(new Label { Text = extra.Name, FontSize = 9, LineBreakMode = LineBreakMode.TailTruncation });
            var add = new Button
            {
                Text = "+ " + extra.Price.ToString("0.00") + " DT",
                FontSize = 10, Padding = new Thickness(8, 2),
                Style = (Style)Application.Current!.Resources["FigmaLimeButton"]
            };
            var id = extra.Id;
            add.Clicked += (s, e) =>
            {
                if (_shop.AddToCart(id)) { msg.Text = Loc.T("Ajouté au panier"); _analytics.Track("cross_sell_add", id.ToString()); Refresh(); }
            };
            stack.Children.Add(add);
            card.Content = stack;
            crossItems.Children.Add(card);
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
        Loc.Apply(this);
        _analytics.Track("cart_view", _shop.CartCount.ToString());
    }

    private void OnMinus(object sender, EventArgs e) { var id = (int)((Button)sender).CommandParameter; _shop.ChangeQty(id, -1); Refresh(); }
    private void OnPlus(object sender, EventArgs e) { var id = (int)((Button)sender).CommandParameter; _shop.ChangeQty(id, 1); Refresh(); }
    private void OnRemove(object sender, EventArgs e)
    {
        var id = (int)((Button)sender).CommandParameter;
        _shop.RemoveFromCart(id);
        _analytics.Track("remove_from_cart", id.ToString());
        Refresh();
    }

    private void OnPromo(object sender, EventArgs e)
    {
        var code = promo.Text?.Trim().ToUpperInvariant();
        var value = _shop.PromoValue(code, _shop.Subtotal);
        if (!string.IsNullOrWhiteSpace(code) && value > 0)
        {
            _shop.ActivePromo = code;
            _shop.ActiveDiscount = _shop.Subtotal > 0 ? value * 100 / _shop.Subtotal : 0;
            msg.Text = Loc.T("✓ Coupon appliqué : -") + value.ToString("0.00") + " DT";
            _analytics.Track("coupon_applied", code!);
        }
        else
        {
            _shop.ActiveDiscount = 0; _shop.ActivePromo = null;
            msg.Text = Loc.T("Code invalide ou non éligible");
            _analytics.Track("coupon_rejected", code ?? "");
        }
        Refresh();
    }

    private async void OnCheckout(object sender, EventArgs e)
    {
        if (!_shop.IsLogged) { await Shell.Current.GoToAsync("login"); return; }
        if (_shop.Data.Cart.Count == 0) { msg.Text = Loc.T("Votre panier est vide"); return; }
        _analytics.Track("checkout_start", _shop.Subtotal.ToString("0.00") + " DT");
        await Shell.Current.GoToAsync("checkout");
    }

    private async void OnShop(object sender, EventArgs e) => await Shell.Current.GoToAsync("//home");
}
