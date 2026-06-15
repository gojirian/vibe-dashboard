using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GithubActionsDashboard.Converters;

/// <summary>
/// <see cref="Visibility.Visible"/> when the bound string has content, otherwise
/// <see cref="Visibility.Collapsed"/>. Used to show banners and messages only when
/// the view model has something to say.
/// </summary>
public sealed class StringToVisibilityConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
