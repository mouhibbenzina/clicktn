using System.Globalization;
using Microsoft.Extensions.Logging;
using ShopMobileMaui.Services;

namespace ShopMobileMaui;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var tunisia = new CultureInfo("fr-TN");
		CultureInfo.DefaultThreadCurrentCulture = tunisia;
		CultureInfo.DefaultThreadCurrentUICulture = tunisia;

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<ShopService>();
		builder.Services.AddSingleton<AppSettings>();
		builder.Services.AddSingleton<AnalyticsService>();
		builder.Services.AddSingleton<ApiClient>();
		builder.Services.AddTransient<Views.OnboardingPage>();
		builder.Services.AddTransient<Views.HomePage>();
		builder.Services.AddTransient<Views.ProductDetailPage>();
		builder.Services.AddTransient<Views.CartPage>();
		builder.Services.AddTransient<Views.CheckoutPage>();
		builder.Services.AddTransient<Views.OrdersPage>();
		builder.Services.AddTransient<Views.OrderDetailPage>();
		builder.Services.AddTransient<Views.ProfilePage>();
		builder.Services.AddTransient<Views.LoginPage>();
		builder.Services.AddTransient<Views.AdminPage>();
		builder.Services.AddTransient<Views.FavoritesPage>();
		builder.Services.AddTransient<Views.ResetPage>();
		builder.Services.AddTransient<Views.ProfileEditPage>();
		builder.Services.AddTransient<Views.AddressesPage>();
		builder.Services.AddTransient<Views.PhoneVerificationPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
