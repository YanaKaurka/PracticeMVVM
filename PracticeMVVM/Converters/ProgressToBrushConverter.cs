using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PracticeMVVM.Converters;

public class ProgressToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        double percent = value switch { double d => d, int i => i, _ => 0 };
        return percent switch
        {
            >= 100 => new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32)),
            >= 50 => new SolidColorBrush(Color.FromRgb(0xF9, 0xA8, 0x25)),
            _ => new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28))
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
