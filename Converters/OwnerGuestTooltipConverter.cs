using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows;
using System.Windows.Media;

namespace BookingApp.Converters
{
    public class OwnerGuestTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo culture) =>
            (value is bool b && b)
                ? "Owner comment – owner has an accommodation at this location"
                : "Guest comment (visited or not visited – see badge)";
        public object ConvertBack(object value, Type t, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}