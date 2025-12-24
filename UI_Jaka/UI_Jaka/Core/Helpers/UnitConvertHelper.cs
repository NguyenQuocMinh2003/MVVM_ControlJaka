using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_Jaka.Core.Helpers
{
    public class UnitConvertHelper
    {
        public static double DegToRad(double deg)
            => deg * Math.PI / 180.0;

        public static double RadToDeg(double rad)
            => rad * 180.0 / Math.PI;
    }
}
