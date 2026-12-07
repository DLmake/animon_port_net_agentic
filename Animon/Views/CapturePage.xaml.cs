using Animon.ViewModels;
namespace Animon.Views;
public partial class CapturePage : ContentPage {
    public CapturePage(CaptureViewModel vm) { InitializeComponent(); BindingContext = vm; }
}
