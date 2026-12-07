using Animon.ViewModels;
namespace Animon.Views;
public partial class MapPage : ContentPage {
    public MapPage(MapViewModel vm) { InitializeComponent(); BindingContext = vm; }
    protected override void OnAppearing() { base.OnAppearing(); ((MapViewModel)BindingContext).LoadCommand.Execute(null); }
}
