using Animon.ViewModels;
namespace Animon.Views.Screens;

public partial class HomeScreen : ContentView {
    public HomeScreen() {
        InitializeComponent();
        var vm = IPlatformApplication.Current!.Services.GetRequiredService<DashboardViewModel>();
        vm.OnViewSighting = ShowSightingDetail;
        BindingContext = vm;
        vm.LoadCommand.Execute(null);
    }

    public void Refresh() => ((DashboardViewModel)BindingContext).LoadCommand.Execute(null);

    void ShowSightingDetail(SightingEntry? entry) {
        if (entry?.Sighting is not Animon.Models.Sighting s) return;
        DetailName.Text = (entry.Species?.CommonName ?? "Unknown").ToUpper();
        DetailRarity.Text = entry.Species?.Rarity is string r
            ? $"RARITY: {r.ToUpper()}"
            : "RARITY: UNKNOWN";
        DetailDate.Text = $"SEEN: {s.SightedAt:MMM dd, yyyy}";
        DetailLocation.Text = s.LocationName is { Length: > 0 } loc
            ? $"LOCATION: {loc.ToUpper()}"
            : s.Lat.HasValue
                ? $"GPS: {s.Lat:F4}, {s.Lng:F4}"
                : "LOCATION: UNKNOWN";
        DetailNotes.Text = s.Notes is { Length: > 0 } notes ? notes : "";
        DetailNotes.IsVisible = DetailNotes.Text.Length > 0;
        DetailOverlay.IsVisible = true;
        _ = DetailOverlay.FadeTo(1, 200);
    }

    async void OnCloseDetailTapped(object? sender, TappedEventArgs e) {
        await DetailOverlay.FadeTo(0, 150);
        DetailOverlay.IsVisible = false;
    }
}
