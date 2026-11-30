using ShopMobileMaui.Services;

namespace ShopMobileMaui.Views;

public partial class OnboardingPage : ContentPage
{
    public OnboardingPage()
    {
        InitializeComponent();
        Loc.Apply(this);
    }

    private void OnNext(object sender, EventArgs e)
    {
        Preferences.Default.Set("figma_onboarding_done", true);
        if (Application.Current is not null && Application.Current.Windows.Count > 0)
            Application.Current.Windows[0].Page = new AppShell();
    }
}
