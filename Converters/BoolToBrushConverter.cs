using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace BookingApp.Converters
{
    public class BoolToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo culture)
        {
            var parts = (parameter as string)?.Split('|');
            var trueColor = (parts != null && parts.Length > 0) ? parts[0] : "#E8F1FF";
            var falseColor = (parts != null && parts.Length > 1) ? parts[1] : "#FFFFFF";
            var hex = (value is bool b && b) ? trueColor : falseColor;
            return (SolidColorBrush)(new BrushConverter().ConvertFrom(hex));
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
