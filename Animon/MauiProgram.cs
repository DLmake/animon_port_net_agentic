using Microsoft.Extensions.Logging;

namespace Animon;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Data
		builder.Services.AddSingleton<Animon.Data.DatabaseContext>();
		builder.Services.AddSingleton<Animon.Data.SpeciesRepository>();
		builder.Services.AddSingleton<Animon.Data.SightingRepository>();

		// Services
		builder.Services.AddSingleton<Animon.Services.SettingsService>();
		builder.Services.AddSingleton<Animon.Services.INaturalistService>();
		builder.Services.AddSingleton<Animon.Services.PhotoService>();
		builder.Services.AddSingleton<Animon.Services.LocationService>();

		// ViewModels
		builder.Services.AddTransient<Animon.ViewModels.DashboardViewModel>();
		builder.Services.AddTransient<Animon.ViewModels.PokedexViewModel>();
		builder.Services.AddTransient<Animon.ViewModels.CaptureViewModel>();
		builder.Services.AddTransient<Animon.ViewModels.SpeciesDetailViewModel>();
		builder.Services.AddTransient<Animon.ViewModels.SightingDetailViewModel>();
		builder.Services.AddTransient<Animon.ViewModels.MapViewModel>();
		builder.Services.AddTransient<Animon.ViewModels.SettingsViewModel>();

		// Pages
		builder.Services.AddTransient<Animon.Views.DashboardPage>();
		builder.Services.AddTransient<Animon.Views.PokedexPage>();
		builder.Services.AddTransient<Animon.Views.CapturePage>();
		builder.Services.AddTransient<Animon.Views.SpeciesDetailPage>();
		builder.Services.AddTransient<Animon.Views.SightingDetailPage>();
		builder.Services.AddTransient<Animon.Views.MapPage>();
		builder.Services.AddTransient<Animon.Views.SettingsPage>();

		return builder.Build();
	}
}
