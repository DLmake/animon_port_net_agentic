using Animon.ViewModels;
namespace Animon.Views;
public partial class SpeciesDetailPage : ContentPage, IQueryAttributable {
    public SpeciesDetailPage(SpeciesDetailViewModel vm) { InitializeComponent(); BindingContext = vm; }
    public void ApplyQueryAttributes(IDictionary<string, object> query) {
        if (query.TryGetValue("id", out var val) && int.TryParse(val?.ToString(), out var id))
            ((SpeciesDetailViewModel)BindingContext).LoadCommand.Execute(id);
    }
}
