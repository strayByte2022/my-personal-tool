using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Tools.Desktop.Utils;

public class ResultColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string result)
        {
            if (result.StartsWith("✓"))
                return Brushes.Green;
            if (result.StartsWith("✗") || result.StartsWith("Error"))
                return Brushes.Red;
        }
        return Brushes.Black;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}