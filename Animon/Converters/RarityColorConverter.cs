using System.Globalization;
namespace Animon.Converters;
public class RarityColorConverter : IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        return (value as string) switch {
            "uncommon"  => Color.FromArgb("#6fcb9f"),
            "rare"      => Color.FromArgb("#93c5fd"),
            "epic"      => Color.FromArgb("#c084fc"),
            "legendary" => Color.FromArgb("#ffe28a"),
            "extinct"   => Color.FromArgb("#fca5a5"),
            _           => Color.FromArgb("#94a3b8"),
        };
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
}
