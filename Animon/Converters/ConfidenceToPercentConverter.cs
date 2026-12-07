using System.Globalization;
namespace Animon.Converters;
public class ConfidenceToPercentConverter : IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value is double d) return $"{(int)(d * 100)}%";
        return "0%";
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
}
