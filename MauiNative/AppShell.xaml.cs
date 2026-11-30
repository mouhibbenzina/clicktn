using Microsoft.Extensions.DependencyInjection;
using ShopMobileMaui.Services;
using ShopMobileMaui.Views;

namespace ShopMobileMaui;

public partial class AppShell : Shell
{
    private readonly ShopService? _shop;

    public AppShell()
    {
        InitializeComponent();
        Loc.LanguageChanged += UpdateLanguage;
        Navigated += (_, _) => { var page = Shell.Current?.CurrentPage; if (page is not null) Loc.Apply(page); };
        UpdateLanguage();

        Routing.RegisterRoute("product", typeof(ProductDetailPage));
        Routing.RegisterRoute("checkout", typeof(CheckoutPage));
        Routing.RegisterRoute("orderDetail", typeof(OrderDetailPage));
        Routing.RegisterRoute("login", typeof(LoginPage));
        Routing.RegisterRoute("favorites", typeof(FavoritesPage));
        Routing.RegisterRoute("reset", typeof(ResetPage));
        Routing.RegisterRoute("profileEdit", typeof(ProfileEditPage));
        Routing.RegisterRoute("addresses", typeof(AddressesPage));

        _shop = IPlatformApplication.Current?.Services.GetService<ShopService>();
        if (_shop is not null)
        {
            _shop.Changed += UpdateAdminTab;
            UpdateAdminTab();
        }

        Dispatcher.Dispatch(async () => { try { await GoToAsync("//home"); } catch { } });
    }

    private void UpdateAdminTab()
    {
        var visible = _shop?.IsAdmin == true;
        if (adminTab.IsVisible != visible) adminTab.IsVisible = visible;
    }

    private void UpdateLanguage()
    {
        foreach (var tab in Items)
            tab.Title = Loc.T(tab.Title);
        Loc.Apply(this);
    }
}
