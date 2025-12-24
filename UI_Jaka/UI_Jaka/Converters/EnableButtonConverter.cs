using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace UI_Jaka.Converters
{
    public class EnableButtonConverter  : IValueConverter
    {
        // Trả về object có Text + Icon + Brush
        //public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    bool enabled = (bool)value;

        //    if (targetType == typeof(Brush))
        //        return enabled ? new SolidColorBrush(Color.FromRgb(90, 90, 90)) : new SolidColorBrush(Color.FromRgb(0, 90, 0));
        //    if (targetType == typeof(string))
        //    {
        //        string icon = enabled ? "🔓" : "🔒";
        //        string text = enabled ? "Disable" : "Enable";
        //        return $"{icon} {text}";
        //    }

        //    return null;
        //}
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool enabled = (bool)value;

            // Kiểm tra parameter để trả về loại dữ liệu
            switch (parameter as string)
            {
                case "Background":
                    return enabled ? new SolidColorBrush(Color.FromRgb(0, 90, 0)) : new SolidColorBrush(Color.FromRgb(45, 45, 45));
                case "Text":
                    return enabled ? "Disable" : "Enable";
                case "Icon":
                    return enabled ? "🔓" : "🔒";
                default:
                    return null;
            }
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
