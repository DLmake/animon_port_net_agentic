using Animon.ViewModels;
namespace Animon.Views;

public partial class GameBoyPage : ContentPage {
    static readonly string[] ScreenNames = ["SETTINGS", "CAPTURE", "HOME", "POKÉDEX", "MAP"];
    const int HomeIndex = 2;
    readonly View[] _screens;
    double _screenWidth;
    int _currentIndex = HomeIndex;
    bool _isAnimating;
    double _panX;

    public GameBoyPage() {
        InitializeComponent();

        _screens = [ScreenUserSettings, ScreenCapture, ScreenHome, ScreenPokedex, ScreenMap];
        FilterBar.BindingContext = ScreenPokedex.BindingContext;
        ((CaptureViewModel)ScreenCapture.BindingContext).OnSaved = () => _ = NavigateTo(HomeIndex);

        var pan = new PanGestureRecognizer();
        pan.PanUpdated += OnScreenPan;
        ScreenContainer.GestureRecognizers.Add(pan);
        ScreenContainer.SizeChanged += (_, _) => {
            _screenWidth = ScreenContainer.Width;
            for (int i = 0; i < _screens.Length; i++)
                _screens[i].TranslationX = (i - _currentIndex) * _screenWidth;
        };
    }

    protected override void OnAppearing() {
        base.OnAppearing();
        View[] halos = [Halo1, Halo2, Halo3];
        new Animation(t => {
            for (int i = 0; i < halos.Length; i++) {
                double wave = (Math.Sin(2 * Math.PI * (t + i / 3.0)) + 1) / 2;
                halos[i].Opacity = 0.2 + 0.8 * wave;
                halos[i].Scale = 0.7 + 0.35 * wave;
            }
        }).Commit(this, "pulse", length: 1800, repeat: () => true);
    }

    protected override void OnDisappearing() {
        base.OnDisappearing();
        this.AbortAnimation("pulse");
    }

    static void Click() {
        try { HapticFeedback.Default.Perform(HapticFeedbackType.Click); } catch { }
    }

    // ── Buttons ───────────────────────────────────────────────────────────
    async void OnDPadTapped(object? sender, TappedEventArgs e) {
        Click();
        string dir = e.Parameter as string ?? "";
        _ = PressDpadAsync();

        if (dir == "L" && _currentIndex > 0)
            await NavigateTo(_currentIndex - 1);
        else if (dir == "R" && _currentIndex < _screens.Length - 1)
            await NavigateTo(_currentIndex + 1);
        else if (dir is "U" or "D")
            Scroll(dir == "U" ? -1 : 1);
    }

    async Task PressDpadAsync() {
        await Dpad.ScaleToAsync(0.93, 60);
        await Dpad.ScaleToAsync(1, 90);
    }

    // U / D scroll whatever is on screen; on the map they pan
    void Scroll(int direction) {
        var screen = _screens[_currentIndex];
        if (screen is Screens.MapScreen map) {
            map.Pan(direction * 120);
            return;
        }
        var lists = ((IVisualTreeElement)screen).GetVisualTreeDescendants()
            .OfType<ScrollView>()
            .Where(s => s.Orientation == ScrollOrientation.Vertical);
        foreach (var list in lists) {
            double max = Math.Max(0, list.ContentSize.Height - list.Height);
            _ = list.ScrollToAsync(0, Math.Clamp(list.ScrollY + direction * 140, 0, max), true);
        }
    }

    async void OnHomeTapped(object? sender, TappedEventArgs e) {
        Click();
        await NavigateTo(HomeIndex);
    }

    async void OnProfileTapped(object? sender, TappedEventArgs e) {
        Click();
        await NavigateTo(0);
    }

    void OnCategoryTapped(object? sender, TappedEventArgs e) {
        if (sender is not Border chip || chip.BindingContext is not string category) return;
        Click();
        ((PokedexViewModel)FilterBar.BindingContext).SelectedCategory = category;
        foreach (var other in ChipRow.Children.OfType<Border>())
            other.BackgroundColor = Color.FromArgb(other == chip ? "#FFF23C" : "#29AAFD");
    }

    // ── Swipe gesture ─────────────────────────────────────────────────────
    async void OnScreenPan(object? sender, PanUpdatedEventArgs e) {
        switch (e.StatusType) {
            case GestureStatus.Started:
                _panX = 0;
                break;
            case GestureStatus.Running:
                _panX = e.TotalX;
                break;
            case GestureStatus.Completed:
                if (_panX < -40 && _currentIndex < _screens.Length - 1)
                    await NavigateTo(_currentIndex + 1);
                else if (_panX > 40 && _currentIndex > 0)
                    await NavigateTo(_currentIndex - 1);
                break;
        }
    }

    // ── Core navigation ───────────────────────────────────────────────────
    async Task NavigateTo(int newIndex) {
        if (_isAnimating || newIndex == _currentIndex) return;

        _isAnimating = true;
        if (_screens[_currentIndex] is Screens.MapScreen leaving)
            leaving.OnLeaving();
        _currentIndex = newIndex;
        ScreenNameLabel.Text = ScreenNames[newIndex];
        FilterBar.IsVisible = _screens[newIndex] == ScreenPokedex;

        await Task.WhenAll(_screens.Select((screen, i) =>
            screen.TranslateToAsync((i - newIndex) * _screenWidth, 0, 280, Easing.CubicOut)));

        _isAnimating = false;

        // Load what the arriving screen shows, so new catches appear
        if (_screens[newIndex] is Screens.MapScreen map)
            map.OnBecomeVisible();
        else if (_screens[newIndex] == ScreenPokedex)
            ScreenPokedex.Refresh();
        else if (_screens[newIndex] == ScreenHome)
            ScreenHome.Refresh();
    }
}
