using Animon.ViewModels;
namespace Animon.Views;
public partial class SightingDetailPage : ContentPage, IQueryAttributable {
    public SightingDetailPage(SightingDetailViewModel vm) { InitializeComponent(); BindingContext = vm; }
    public void ApplyQueryAttributes(IDictionary<string, object> query) {
        if (query.TryGetValue("id", out var val) && int.TryParse(val?.ToString(), out var id))
            ((SightingDetailViewModel)BindingContext).LoadCommand.Execute(id);
    }
}
