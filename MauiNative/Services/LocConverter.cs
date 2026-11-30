using System.Globalization;
using Microsoft.Maui.Controls;

namespace ShopMobileMaui.Services;

/// <summary>Binding converter that translates catalog and order strings at render time.</summary>
public sealed class LocConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is null ? null : Loc.T(value.ToString());

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value;
}
