using System.Globalization;
namespace Animon.Converters;
public class HtmlSourceConverter : IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        return new HtmlWebViewSource { Html = value?.ToString() ?? "" };
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
}
