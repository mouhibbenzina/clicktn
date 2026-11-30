using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using ShopMobileMaui.Services;

namespace ShopMobileMaui;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		UserAppTheme = Preferences.Get("dark", false) ? AppTheme.Dark : AppTheme.Light;
		try { CultureInfo.CurrentCulture = new CultureInfo(Preferences.Get("lang", "fr")); }
		catch { /* locale not installed on device */ }
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		Page start = Preferences.Default.Get("figma_onboarding_done", false)
			? new AppShell()
			: new Views.OnboardingPage();
		Loc.SetCulture(Loc.Language);
		Loc.Apply(start);
		return new Window(start);
	}
}