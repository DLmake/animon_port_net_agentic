using Animon.ViewModels;
namespace Animon.Views.Screens;

public partial class UserSettingsScreen : ContentView {
    public UserSettingsScreen() {
        InitializeComponent();
        var settingsVm = IPlatformApplication.Current!.Services.GetRequiredService<SettingsViewModel>();
        BindingContext = settingsVm;
        _ = LoadStatsAsync();
    }

    async Task LoadStatsAsync() {
        var sightingRepo = IPlatformApplication.Current!.Services.GetRequiredService<Animon.Data.SightingRepository>();
        var stats = await sightingRepo.GetStatsAsync();
        StatTotal.Text = stats.total.ToString();
        StatAnimals.Text = stats.animals.ToString();
        StatInsects.Text = stats.insects.ToString();
        StatPlants.Text = stats.plants.ToString();
        StatLegendary.Text = stats.legendary.ToString();
    }
}
