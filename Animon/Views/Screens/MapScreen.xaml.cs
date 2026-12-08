using Animon.ViewModels;
namespace Animon.Views.Screens;

public partial class MapScreen : ContentView {
    WebView? _webView;

    public MapScreen() {
        InitializeComponent();
        var vm = IPlatformApplication.Current!.Services.GetRequiredService<MapViewModel>();
        BindingContext = vm;
    }

    // Called by GameBoyPage when this screen slides into view
    public void OnBecomeVisible() {
        if (_webView != null) {
            _webView.IsVisible = true;
            // reloads the page only if there are new catches
            ((MapViewModel)BindingContext).LoadCommand.Execute(null);
            return;
        }

        var vm = (MapViewModel)BindingContext;
        vm.LoadCommand.Execute(null);

        var webView = _webView = new WebView {
            Source = new HtmlWebViewSource { Html = vm.MapHtml ?? "" }
        };

        // Keep MapHtml in sync via PropertyChanged
        vm.PropertyChanged += (_, e) => {
            if (e.PropertyName == nameof(vm.MapHtml))
                MainThread.BeginInvokeOnMainThread(() =>
                    webView.Source = new HtmlWebViewSource { Html = vm.MapHtml ?? "" });
        };

        MapSpinner.IsVisible = false;
        MapSpinner.IsRunning = false;
        MapContainer.Children.Add(webView);
    }

    public void Pan(int dy) => _ = _webView?.EvaluateJavaScriptAsync($"map.panBy([0,{dy}])");

    // Android crashes in RenderThread if the WebView is drawn while sliding off screen
    public void OnLeaving() {
        if (_webView != null) _webView.IsVisible = false;
    }
}
