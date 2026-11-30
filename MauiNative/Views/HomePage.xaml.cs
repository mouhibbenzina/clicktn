using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel;
using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class HomePage : ContentPage
{
    private readonly ShopService _shop;
    private readonly AnalyticsService _analytics;
    private readonly Microsoft.Maui.Dispatching.IDispatcherTimer _timer;
    private readonly ObservableCollection<ShopProduct> _visibleProducts = new();
    private int _secondsLeft = 23 * 3600 + 10 * 60 + 27;
    private string _cat = "Tous";

    public HomePage(ShopService shop, AnalyticsService analytics)
    {
        InitializeComponent();
        _shop = shop;
        _analytics = analytics;
        _analytics.Track("home_view", "session");
        cv.ItemsSource = _visibleProducts;
        BuildChips();
        Refresh();
        Loc.LanguageChanged += OnLanguageChanged;
        _shop.Changed += OnShopChanged;
        Loc.Apply(this);
        _ = InitializeCloudAsync();

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (s, e) =>
        {
            if (_secondsLeft > 0) _secondsLeft--;
            countdown.Text = $"{_secondsLeft / 3600:00}h :{_secondsLeft / 60 % 60:00}m : {_secondsLeft % 60:00}s";
        };
        _timer.Start();
    }

    private void BuildChips()
    {
        chips.Children.Clear();
        foreach (var c in new[] { "Tous" }.Concat(_shop.Data.Categories.Select(x => x.Name)))
        {
            var b = new Button { Text = Loc.T(c), FontSize = 12, Padding = new Thickness(14, 6), BackgroundColor = c == _cat ? Color.FromArgb("#111111") : Color.FromArgb("#E3F3BA"), TextColor = c == _cat ? Colors.White : Color.FromArgb("#111111"), CornerRadius = 20 };
            var cat = c;
            b.Clicked += (s, e) => { _cat = cat; BuildChips(); Refresh(); };
            chips.Children.Add(b);
        }
    }

    private void Refresh()
    {
        var list = _shop.Search(search.Text ?? "", _cat);
        switch (sort.SelectedIndex)
        {
            case 1: list = list.OrderBy(p => p.Price).ToList(); break;
            case 2: list = list.OrderByDescending(p => p.Price).ToList(); break;
            case 3: list = list.OrderByDescending(p => p.Rating).ToList(); break;
            default: list = list.OrderByDescending(p => p.Featured).ThenBy(p => p.Id).ToList(); break;
        }
        _visibleProducts.Clear();
        foreach (var p in list) _visibleProducts.Add(p);
        RefreshSections();
    }

    private void RefreshSections()
    {
        deals.ItemsSource = _shop.Data.Products.Where(p => p.Featured || p.Rating >= 4.5).Take(8).ToList();
        electronic.ItemsSource = _shop.Data.Products.Where(p => p.CategoryId == 1).Take(8).ToList();
        recent.ItemsSource = _shop.RecentlyViewedProducts;
        recentBlock.IsVisible = _shop.RecentlyViewedProducts.Count > 0;
        bestSellers.ItemsSource = _shop.BestSellers;
        recommended.ItemsSource = _shop.Recommendations();
        recommendedBlock.IsVisible = _shop.Recommendations().Count > 0;
        var addr = _shop.MyAddresses.FirstOrDefault();
        homeAddress.Text = addr is null ? Loc.T("Ajoutez une adresse de livraison") : ShopService.FormatAddress(addr);
        RefreshCartNudge();
    }

    private async Task InitializeCloudAsync()
    {
        await _shop.InitializeCloudAsync().ConfigureAwait(false);
        await MainThread.InvokeOnMainThreadAsync(Refresh);
    }

    private void RefreshCartNudge()
    {
        var count = _shop.CartCount;
        cartNudge.IsVisible = count > 0;
        if (count == 0) return;
        cartNudgeText.Text = count == 1
            ? Loc.T("Vous avez 1 article en attente. Finalisez votre commande.")
            : Loc.Fmt("Vous avez {0} articles en attente. Finalisez votre commande.", count);
        _analytics.Track("cart_reminder_shown", count.ToString());
    }

    private async void OnCartNudge(object sender, EventArgs e)
    {
        _analytics.Track("cart_reminder_click", _shop.CartCount.ToString());
        await Shell.Current.GoToAsync("//cart");
    }

    private void OnLanguageChanged()
    {
        BuildChips();
        RefreshSections();
        Loc.Apply(this);
    }

    private void OnShopChanged()
    {
        RefreshSections();
        Loc.Apply(this);
    }

    private void OnSort(object sender, EventArgs e) => Refresh();

    private async Task ApplyFilterAsync(string cat, string query = "")
    {
        _cat = cat;
        search.Text = query;
        sort.SelectedIndex = 0;
        BuildChips();
        Refresh();
        await homeScroll.ScrollToAsync(cv, ScrollToPosition.Start, true);
    }

    private async void OnSeeAllDeals(object sender, EventArgs e) => await ApplyFilterAsync("Tous");

    private async void OnSeeAllElectronics(object sender, EventArgs e) => await ApplyFilterAsync("Électronique");

    private async void OnCategory(object sender, EventArgs e)
    {
        var cat = ReferenceEquals(sender, catPets) ? "Maison" : "Vêtements";
        await ApplyFilterAsync(cat);
    }

    private async void OnBrand(object sender, EventArgs e)
    {
        var query = ReferenceEquals(sender, brandApple) ? "Smartphone"
            : ReferenceEquals(sender, brandSamsung) ? "Montre"
            : ReferenceEquals(sender, brandSony) ? "Casque" : "Lampe";
        await ApplyFilterAsync("Tous", query);
    }

    private void OnSearch(object sender, TextChangedEventArgs e) => Refresh();

    private async void OnRefresh(object sender, EventArgs e)
    {
        Refresh();
        refresh.IsRefreshing = false;
        await Task.Delay(200);
    }
    private void OnMore(object sender, EventArgs e)
    {
        // Append only genuinely new items. Replacing ItemsSource here is what made
        // the grid jump back to the top while the user was scrolling.
        var more = _shop.Search(search.Text ?? "", _cat).Where(p => !_visibleProducts.Contains(p)).Take(6).ToList();
        foreach (var p in more) _visibleProducts.Add(p);
    }
    private async void OnElectronic(object sender, SelectionChangedEventArgs e)
    {
        if (electronic.SelectedItem is ShopProduct p)
        {
            electronic.SelectedItem = null;
            await Shell.Current.GoToAsync($"product?Id={p.Id}");
        }
    }

    private void OnCoupon(object sender, EventArgs e)
    {
        var p = _shop.Data.Promos.FirstOrDefault(x => x.Code == "DCYBAGA");
        if (p is not null)
        {
            _shop.ActivePromo = p.Code;
            _shop.ActiveDiscount = p.Discount;
            couponMsg.Text = Loc.T("Coupon appliqué — -50% dans votre panier");
            _analytics.Track("coupon_applied", p.Code);
        }
    }

    private async void OnAddress(object sender, EventArgs e) => await Shell.Current.GoToAsync("addresses");

    private async void OnNotifications(object sender, EventArgs e)
    {
        var items = _shop.Data.Notifications.Where(n => n.UserId == _shop.CurrentUser?.Id).Take(5).ToList();
        await DisplayAlert(Loc.T("Notifications"), items.Count == 0
            ? Loc.T("No new notifications. Sign in to see your updates.")
            : string.Join("\n\n", items.Select(n => (n.Read ? "• " : "● ") + n.Message)), "OK");
    }

    private async void OnDeal(object sender, SelectionChangedEventArgs e)
    {
        if (deals.SelectedItem is ShopProduct p)
        {
            deals.SelectedItem = null;
            await Shell.Current.GoToAsync($"product?Id={p.Id}");
        }
    }
    private async void OnRecent(object sender, SelectionChangedEventArgs e)
    {
        if (recent.SelectedItem is ShopProduct p) { recent.SelectedItem = null; await Shell.Current.GoToAsync($"product?Id={p.Id}"); }
    }
    private async void OnBestSeller(object sender, SelectionChangedEventArgs e)
    {
        if (bestSellers.SelectedItem is ShopProduct p) { bestSellers.SelectedItem = null; await Shell.Current.GoToAsync($"product?Id={p.Id}"); }
    }
    private async void OnRecommendedHome(object sender, SelectionChangedEventArgs e)
    {
        if (recommended.SelectedItem is ShopProduct p) { recommended.SelectedItem = null; await Shell.Current.GoToAsync($"product?Id={p.Id}"); }
    }
    private async void OnProductSelected(object sender, SelectionChangedEventArgs e)
    {
        if (cv.SelectedItem is ShopProduct p)
        {
            cv.SelectedItem = null;
            await Shell.Current.GoToAsync($"product?Id={p.Id}");
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Keep the product grid and its scroll position; only refresh the sections
        // that can change while the user is on another page.
        RefreshSections();
        Loc.Apply(this);
    }
}


