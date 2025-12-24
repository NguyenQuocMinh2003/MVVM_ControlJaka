using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_Jaka.Teach
{
    public class TeachPoint
    {
        public string Name { get; set; }

        // joint (rad)
        public double[] Joint { get; set; } = new double[6];

        // cartesian (mm / deg)
        public double[] Pose { get; set; } = new double[6];
        // Cartesian – chỉ để hiển thị
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Rx { get; set; }
        public double Ry { get; set; }
        public double Rz { get; set; }

        public bool IsJoint { get; set; } = true;

        public double Speed { get; set; } = 30;
        public int Wait { get; set; } = 0; //ms
    }
}
