namespace Animon;
public partial class AppShell : Shell {
    public AppShell() {
        InitializeComponent();
        Routing.RegisterRoute("sighting-detail", typeof(Views.SightingDetailPage));
        Routing.RegisterRoute("species-detail", typeof(Views.SpeciesDetailPage));
    }
}
