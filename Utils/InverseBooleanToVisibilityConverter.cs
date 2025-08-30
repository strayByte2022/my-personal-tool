using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Tools.Desktop.Utils;

public class InverseBooleanToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            // Check if we want inverse behavior
            bool inverse = parameter?.ToString() == "Inverse";
            
            if (inverse)
                return boolValue ? Visibility.Collapsed : Visibility.Visible;
            else
                return boolValue ? Visibility.Visible : Visibility.Collapsed;
        }
        return Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Visibility visibility)
        {
            bool inverse = parameter?.ToString() == "Inverse";
            
            if (inverse)
                return visibility == Visibility.Collapsed;
            else
                return visibility == Visibility.Visible;
        }
        return false;
    }
}