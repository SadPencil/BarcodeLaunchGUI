using Avalonia.Data.Converters;
using System.Globalization;

namespace BarcodeLaunch.ViewModels;
public class IntToStringConverter : IValueConverter {
    public static readonly IntToStringConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value is int i) {
            return i.ToString();
        }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value is string s) {
            return int.Parse(s);
        }
        else {
            // Cs_Txt_ValueMustBeString: The value must be a string.
            throw new InvalidCastException(LocalizationResources.TextResources.Cs_Txt_ValueMustBeString);
        }
    }
}
