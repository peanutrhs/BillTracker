using System;
using System.Globalization;
using System.Windows.Data;

namespace BillTracker.Classes
{
    public class TypeToTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Returns the Type of the object (e.g., Project, BOM, or BOMItem)
            return value?.GetType();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}