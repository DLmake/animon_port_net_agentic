using CommunityToolkit.Mvvm.ComponentModel;
namespace Animon.ViewModels;
public partial class BaseViewModel : ObservableObject {
    [ObservableProperty] bool isBusy;
    [ObservableProperty] string title = "";
    public bool IsNotBusy => !IsBusy;
    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(IsNotBusy));
}
