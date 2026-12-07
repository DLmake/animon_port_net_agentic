using System.Globalization;
namespace Animon.Converters;
public class CategoryEmojiConverter : IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        return (value as string) switch {
            "bird"      => "🐦",
            "mammal"    => "🐾",
            "reptile"   => "🦎",
            "amphibian" => "🐸",
            "insect"    => "🐛",
            "arachnid"  => "🕷️",
            "plant"     => "🌿",
            "fungi"     => "🍄",
            "fish"      => "🐟",
            _           => "🌍",
        };
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
}
