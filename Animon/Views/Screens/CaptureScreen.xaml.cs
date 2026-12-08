using Animon.ViewModels;
namespace Animon.Views.Screens;

public partial class CaptureScreen : ContentView {
    public CaptureScreen() {
        InitializeComponent();
        BindingContext = IPlatformApplication.Current!.Services.GetRequiredService<CaptureViewModel>();
    }
}
