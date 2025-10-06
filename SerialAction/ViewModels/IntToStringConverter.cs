using Avalonia.Data.Converters;
using System.Globalization;

namespace SerialAction.ViewModels;
public class IntToStringConverter : IValueConverter {
    public static readonly IntToStringConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value is int i) {
            return i.ToString();
        }

        return null; // Do not show anything if not set
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value is string s) {
            return int.Parse(s);
        }
        else {
            throw new InvalidCastException("The value must be a string");
        }
    }
}
