using Microsoft.Extensions.Logging;
using Animon.Data;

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
				fonts.AddFont("PressStart2P-Regular.ttf", "PressStart2P");
			});

		// Data
		builder.Services.AddSingleton<DatabaseContext>();
		builder.Services.AddSingleton<SpeciesRepository>();
		builder.Services.AddSingleton<SightingRepository>();

		// Services
		builder.Services.AddSingleton<Animon.Services.SettingsService>();
		builder.Services.AddSingleton<Animon.Services.INaturalistService>();
		builder.Services.AddSingleton<Animon.Services.PhotoService>();
		builder.Services.AddSingleton<Animon.Services.LocationService>();

		// ViewModels
		builder.Services.AddSingleton<Animon.ViewModels.GameBoyViewModel>();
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

#if DEBUG
		builder.Logging.AddDebug();
#endif

		var app = builder.Build();

		// Run DB init on a background thread so we don't block the Android main thread (causes ANR)
		var db = app.Services.GetRequiredService<DatabaseContext>();
		Task.Run(async () => await db.InitializeAsync()).GetAwaiter().GetResult();

		return app;
	}
}
