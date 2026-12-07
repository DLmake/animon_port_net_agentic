using System.Globalization;
namespace Animon.Converters;
public class NullToBoolConverter : IValueConverter {
    // Returns true if value is NOT null/empty. Pass parameter="invert" to flip.
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        bool notNull = value is not null && value.ToString() != "";
        return parameter?.ToString() == "invert" ? !notNull : notNull;
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
}
