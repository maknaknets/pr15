using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfApp3
{
    public class PriceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal)
            {
                decimal price = (decimal)value;
                return string.Format(culture, "{0:C0}", price);
            }
            if (value is double)
            {
                double price = (double)value;
                return string.Format(culture, "{0:C0}", price);
            }
            if (value is int)
            {
                int price = (int)value;
                return string.Format(culture, "{0:C0}", price);
            }
            return value != null ? value.ToString() : "0 ₽";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}