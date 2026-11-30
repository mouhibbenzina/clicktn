using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class FavoritesPage : ContentPage
{
    private readonly ShopService _shop;
    public FavoritesPage(ShopService shop)
    {
        InitializeComponent();
        _shop = shop;
        Refresh();
        Loc.LanguageChanged += OnLanguageChanged;
        Loc.Apply(this);
    }
    private void Refresh() => cv.ItemsSource = _shop.MyFavorites.ToList();
    private void OnLanguageChanged() { Refresh(); Loc.Apply(this); }
    protected override void OnAppearing() { base.OnAppearing(); Refresh(); Loc.Apply(this); }
    private async void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        if (cv.SelectedItem is ShopProduct p) { cv.SelectedItem = null; await Shell.Current.GoToAsync($"product?Id={p.Id}"); }
    }
}


