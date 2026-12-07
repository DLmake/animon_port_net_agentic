using CommunityToolkit.Mvvm.ComponentModel;
namespace Animon.ViewModels;
public partial class BaseViewModel : ObservableObject {
    [ObservableProperty] bool isBusy;
    [ObservableProperty] string title = "";
}
