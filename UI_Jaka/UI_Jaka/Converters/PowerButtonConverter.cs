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
    public class PowerButtonConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool powerOn = (bool)value;

            // Kiểm tra parameter để trả về loại dữ liệu
            switch (parameter as string)
            {
                case "Background":
                    return powerOn ? new SolidColorBrush(Color.FromRgb(0, 90, 0)) : new SolidColorBrush(Color.FromRgb(45,45,45));
                case "Text":
                    return powerOn ? "Power OFF" : "Power ON";
                case "Icon":
                    return powerOn ? "🟢" : "⚪";
                default:
                    return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
