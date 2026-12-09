using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace APRILSI.Converters;

public sealed class DecimalFormatConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values is null || values.Length < 2)
        {
            return string.Empty;
        }

        if (values[0] is null || values[0] == DependencyProperty.UnsetValue)
        {
            return string.Empty;
        }

        if (!TryConvertToDouble(values[0], out double numericValue) || !double.IsFinite(numericValue))
        {
            return "—";
        }

        int decimalPlaces = 6;
        if (values[1] is int intPlaces)
        {
            decimalPlaces = Math.Clamp(intPlaces, 0, 12);
        }
        else if (values[1] is string strPlaces && int.TryParse(strPlaces, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedPlaces))
        {
            decimalPlaces = Math.Clamp(parsedPlaces, 0, 12);
        }

        return FormatNumber(numericValue, decimalPlaces);
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("DecimalFormatConverter is a one-way display converter.");
    }

    public static string FormatNumber(double value, int decimalPlaces)
    {
        if (!double.IsFinite(value))
        {
            return "—";
        }

        int clampedPlaces = Math.Clamp(decimalPlaces, 0, 12);
        string formatted = value.ToString($"F{clampedPlaces}", CultureInfo.InvariantCulture);

        // Normalize negative zero (e.g., "-0.000000" -> "0.000000").
        if (formatted.StartsWith("-", StringComparison.Ordinal) &&
            double.TryParse(formatted, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) &&
            parsed == 0.0)
        {
            return formatted[1..];
        }

        return formatted;
    }

    private static bool TryConvertToDouble(object rawValue, out double result)
    {
        switch (rawValue)
        {
            case double d:
                result = d;
                return true;
            case float f:
                result = f;
                return true;
            case decimal m:
                result = (double)m;
                return true;
            case int i:
                result = i;
                return true;
            case long l:
                result = l;
                return true;
            case string s:
                return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
            default:
                result = double.NaN;
                return false;
        }
    }
}