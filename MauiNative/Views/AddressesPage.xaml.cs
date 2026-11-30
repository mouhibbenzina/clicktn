using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class AddressesPage : ContentPage
{
    private readonly ShopService _shop;

    public AddressesPage(ShopService shop)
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
        list.Children.Clear();
        var addresses = _shop.MyAddresses;
        empty.IsVisible = addresses.Count == 0;
        empty.Text = Loc.T("Aucune adresse enregistrée");
        foreach (var a in addresses)
        {
            var row = new HorizontalStackLayout { Spacing = 8 };
            row.Children.Add(new Label
            {
                Text = ShopService.FormatAddress(a),
                FontSize = 12,
                VerticalOptions = LayoutOptions.Center
            });
            var del = new Button
            {
                Text = "✕",
                BackgroundColor = Color.FromArgb("#dc2626"),
                TextColor = Colors.White,
                WidthRequest = 40
            };
            del.Clicked += (s, e) => { _shop.DeleteAddress(a.Id); Refresh(); };
            row.Children.Add(del);
            list.Children.Add(row);
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
        Loc.Apply(this);
    }

    private async void OnAdd(object sender, EventArgs e)
    {
        if (!_shop.IsLogged)
        {
            await DisplayAlert(Loc.T("Adresse"), Loc.T("Connectez-vous pour enregistrer une adresse."), "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(rue.Text) || string.IsNullOrWhiteSpace(ville.Text) || string.IsNullOrWhiteSpace(cp.Text))
        {
            await DisplayAlert(Loc.T("Adresse"), Loc.T("Veuillez remplir la rue, la ville et le code postal."), "OK");
            return;
        }
        var savedLabel = string.IsNullOrWhiteSpace(label.Text) ? Loc.T("Domicile") : label.Text.Trim();
        _shop.AddAddress(savedLabel, rue.Text.Trim(), ville.Text.Trim(), cp.Text.Trim(), Loc.T("Tunisie"));
        label.Text = rue.Text = ville.Text = cp.Text = "";
        Refresh();
    }
}
