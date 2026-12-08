using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;

public partial class GameBoyViewModel : ObservableObject {
    public const int IndexUserSettings = 0;
    public const int IndexCapture = 1;
    public const int IndexHome = 2;
    public const int IndexPokedex = 3;
    public const int IndexMap = 4;
    public const int MaxIndex = 4;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoLeft))]
    [NotifyPropertyChangedFor(nameof(CanGoRight))]
    int currentIndex = IndexHome;

    [ObservableProperty] string userName = "TRAINER";

    public bool CanGoLeft => CurrentIndex > 0;
    public bool CanGoRight => CurrentIndex < MaxIndex;

    [RelayCommand(CanExecute = nameof(CanGoLeft))]
    void NavigateLeft() => CurrentIndex--;

    [RelayCommand(CanExecute = nameof(CanGoRight))]
    void NavigateRight() => CurrentIndex++;

    [RelayCommand]
    void GoToUserSettings() => CurrentIndex = IndexUserSettings;
}
