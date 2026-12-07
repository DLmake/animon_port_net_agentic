using Animon.ViewModels;
namespace Animon.Views;
public partial class PokedexPage : ContentPage {
    public PokedexPage(PokedexViewModel vm) { InitializeComponent(); BindingContext = vm; }
    protected override void OnAppearing() { base.OnAppearing(); ((PokedexViewModel)BindingContext).LoadCommand.Execute(null); }
}
