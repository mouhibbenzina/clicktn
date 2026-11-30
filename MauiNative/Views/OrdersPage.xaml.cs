using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class OrdersPage : ContentPage
{
    private readonly ShopService _shop;
    public OrdersPage(ShopService shop)
    {
        InitializeComponent();
        _shop = shop;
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
        var orders = _shop.MyOrders;
        cv.ItemsSource = orders;
        var notLogged = !_shop.IsLogged;
        emptyBox.IsVisible = orders.Count == 0;
        emptyText.Text = Loc.T(notLogged
            ? "Connectez-vous pour voir vos commandes."
            : "Vous n'avez pas encore de commandes.");
        loginBtn.IsVisible = notLogged;

        var unread = _shop.MyNotifications.Where(n => !n.Read).ToList();
        notifBox.IsVisible = unread.Count > 0;
        notifs.Text = string.Join("\n", unread.Select(n => "🔔 " + n.Message));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
        await _shop.LoadMyOrdersCloudAsync();
        Refresh();
        Loc.Apply(this);
    }
    private void OnReadNotifs(object sender, EventArgs e) { _shop.ReadNotifications(); Refresh(); }
    private async void OnLogin(object sender, EventArgs e) => await Shell.Current.GoToAsync("login");
    private async void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        if (cv.SelectedItem is ShopOrder o && _shop.MyOrder(o.Id) is not null)
        {
            cv.SelectedItem = null;
            await Shell.Current.GoToAsync($"orderDetail?Id={o.Id}");
        }
    }
}


