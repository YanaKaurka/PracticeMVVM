using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;

namespace PracticeMVVM.Converters;

public class PercentToWidthConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        double percent = value switch { double d => d, int i => i, _ => 0 };

        double max = 150;
        if (parameter is string s && double.TryParse(s, NumberStyles.Any, culture, out var p))
            max = p;

        return Math.Max(0, Math.Min(max, max * percent / 100.0));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
