using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace UI_Jaka.Validation
{
    public class DoubleRangeRule : ValidationRule
    {
        public double Min { get; set; }
        public double Max { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
                return new ValidationResult(false, "Value is required");

            if (!double.TryParse(value.ToString(), out double d))
                return new ValidationResult(false, "Invalid number");

            if (d < Min || d > Max)
                return new ValidationResult(false, $"Range: {Min} ~ {Max}");

            return ValidationResult.ValidResult;
        }
    }
}
