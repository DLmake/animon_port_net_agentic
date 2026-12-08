using System.Globalization;
namespace Animon.Converters;
public class RarityColorConverter : IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        return (value as string) switch {
            "uncommon"  => Color.FromArgb("#17874B"),
            "rare"      => Color.FromArgb("#1479C9"),
            "epic"      => Color.FromArgb("#8E44C9"),
            "legendary" => Color.FromArgb("#B87400"),
            "extinct"   => Color.FromArgb("#B00F2A"),
            _           => Color.FromArgb("#6B7C8C"),
        };
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
}
