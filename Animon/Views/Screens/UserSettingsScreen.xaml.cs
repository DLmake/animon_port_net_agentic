using Animon.ViewModels;
namespace Animon.Views.Screens;

public partial class UserSettingsScreen : ContentView {
    public UserSettingsScreen() {
        InitializeComponent();
        var settingsVm = IPlatformApplication.Current!.Services.GetRequiredService<SettingsViewModel>();
        BindingContext = settingsVm;
        VersionLabel.Text = $"Version {AppInfo.Current.VersionString}";
        _ = LoadStatsAsync();
    }

    // close the keyboard so the confirmation under the button is visible
    async void OnSaveKeyTapped(object? sender, TappedEventArgs e) =>
        await KeyEntry.HideSoftInputAsync(CancellationToken.None);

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
