using Animon.Converters;
using Animon.Models;
using Animon.ViewModels;
using Microsoft.Maui.Controls.Shapes;
namespace Animon.Views.Screens;

public partial class PokedexScreen : ContentView {
    const int Columns = 5, MinRows = 8;
    static readonly CategoryEmojiConverter Emoji = new();
    static readonly RarityColorConverter Rarity = new();
    readonly PokedexViewModel _vm;

    public PokedexScreen() {
        InitializeComponent();
        _vm = IPlatformApplication.Current!.Services.GetRequiredService<PokedexViewModel>();
        _vm.OnViewSpecies = ShowSpeciesDetail;
        BindingContext = _vm;
        _vm.PropertyChanged += (_, e) => {
            if (e.PropertyName == nameof(_vm.FilteredSpecies)) BuildGrid();
        };
        Scroller.SizeChanged += (_, _) => BuildGrid();
        _vm.LoadCommand.Execute(null);
    }

    public void Refresh() => _vm.LoadCommand.Execute(null);

    // A full keypad of slots: species fill the first ones, the rest stay blank
    void BuildGrid() {
        double size = Scroller.Width / Columns;
        if (size <= 0) return;
        var species = _vm.FilteredSpecies;
        int rows = Math.Max(MinRows, (species.Count + Columns - 1) / Columns);

        Cells.Children.Clear();
        Cells.RowDefinitions.Clear();
        Cells.ColumnDefinitions.Clear();
        for (int c = 0; c < Columns; c++) Cells.ColumnDefinitions.Add(new ColumnDefinition(size));
        for (int r = 0; r < rows; r++) Cells.RowDefinitions.Add(new RowDefinition(size));
        for (int i = 0; i < rows * Columns; i++)
            Cells.Add(Cell(i < species.Count ? species[i] : null), i % Columns, i / Columns);

        CaughtCount.Text = $"{species.Count(s => s.IsCaught)}/{species.Count}";
    }

    View Cell(SpeciesEntry? entry) {
        bool caught = entry?.IsCaught == true;
        var cell = new Border {
            Stroke = Color.FromArgb("#14425E"),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 3 },
            Background = new LinearGradientBrush(new GradientStopCollection {
                new(Color.FromArgb(caught ? "#FFFFFF" : "#6FD0FF"), 0),
                new(Color.FromArgb(caught ? "#CDEFFF" : "#1E93E6"), 1),
            }, new Point(0, 0), new Point(0, 1)),
        };
        if (entry == null) return cell;

        var content = new Grid();
        bool hasPhoto = entry.PhotoPath != null;
        if (hasPhoto)
            content.Add(new Microsoft.Maui.Controls.Image { Source = ImageSource.FromFile(entry.PhotoPath!), Aspect = Aspect.AspectFill });
        else
            content.Add(new Label {
                Text = (string)Emoji.Convert(entry.Species.Category, typeof(string), null, null!)!,
                TextColor = Colors.Black, FontSize = 28, Opacity = caught ? 1 : 0.35,
                HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center,
            });
        content.Add(new Label {
            Text = entry.Species.Id.ToString("00"), FontFamily = "PressStart2P", FontSize = 6,
            TextColor = hasPhoto ? Colors.White : Color.FromArgb("#0B2C40"), Margin = 4,
            BackgroundColor = hasPhoto ? Color.FromArgb("#B0000000") : Colors.Transparent,
            Padding = hasPhoto ? 2 : 0,
            HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Start,
        });
        if (caught)
            content.Add(new BoxView {
                Color = (Color)Rarity.Convert(entry.Species.Rarity, typeof(Color), null, null!)!,
                HeightRequest = 4, CornerRadius = 2, Margin = new Thickness(10, 0, 10, 4),
                VerticalOptions = LayoutOptions.End,
            });
        cell.Content = content;
        SemanticProperties.SetDescription(cell, entry.Species.CommonName);

        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => _vm.ViewSpeciesCommand.Execute(entry);
        cell.GestureRecognizers.Add(tap);
        return cell;
    }

    void ShowSpeciesDetail(SpeciesEntry? entry) {
        if (entry?.Species is not Species sp) return;
        DetailName.Text = sp.CommonName.ToUpper();
        DetailScientific.Text = sp.ScientificName;
        DetailRarity.Text = $"RARITY: {sp.Rarity.ToUpper()}";
        DetailCategory.Text = $"TYPE: {sp.Category.ToUpper()}";
        DetailPhoto.Source = entry.PhotoPath is string photo ? ImageSource.FromFile(photo) : null;
        DetailPhoto.IsVisible = entry.PhotoPath != null;
        _ = DetailScroll.ScrollToAsync(0, 0, false);
        DetailDescription.Text = string.IsNullOrEmpty(sp.Description)
            ? "No description available."
            : sp.Description;
        DetailOverlay.IsVisible = true;
        _ = DetailOverlay.FadeToAsync(1, 200);
    }

    async void OnCloseDetailTapped(object? sender, TappedEventArgs e) {
        await DetailOverlay.FadeToAsync(0, 150);
        DetailOverlay.IsVisible = false;
    }
}
