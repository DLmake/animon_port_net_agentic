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
			});

		builder.Services.AddSingleton<DatabaseContext>();
		builder.Services.AddSingleton<SpeciesRepository>();
		builder.Services.AddSingleton<SightingRepository>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		var app = builder.Build();

		var db = app.Services.GetRequiredService<DatabaseContext>();
		db.InitializeAsync().GetAwaiter().GetResult();

		return app;
	}
}
