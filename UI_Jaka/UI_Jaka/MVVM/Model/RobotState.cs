using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI_Jaka.Core;

namespace UI_Jaka.MVVM.Model
{
    public class RobotState : ObservableObject
    {
        private bool _powerOn;
        public bool PowerOn
        {
            get => _powerOn;
            set { _powerOn = value; OnPropertyChanged(); }
        }

        private bool _enabled;
        public bool Enabled
        {
            get => _enabled;
            set { _enabled = value; OnPropertyChanged(); }
        }

        private bool _error;
        public bool Error
        {
            get => _error;
            set { _error = value; OnPropertyChanged(); }
        }

        private double[] _joints = new double[6];
        public double[] Joints
        {
            get => _joints;
            set { _joints = value; OnPropertyChanged(); }
        }

        private double[] _tcpPose = new double[6];
        public double[] TcpPose
        {
            get => _tcpPose;
            set { _tcpPose = value; OnPropertyChanged(); }
        }

        private double _speedRatio;
        public double SpeedRatio
        {
            get => _speedRatio;
            set { _speedRatio = value; OnPropertyChanged(); }
        }


        public class PayloadInfo
        {
            public double Mass { get; set; }
            public double Cx { get; set; }
            public double Cy { get; set; }
            public double Cz { get; set; }
        }

        private PayloadInfo _payload = new PayloadInfo();
        public PayloadInfo Payload
        {
            get => _payload;
            set { _payload = value; OnPropertyChanged(); }
        }

        // Bạn có thể thêm timestamp hoặc trạng thái chi tiết khác tại đây
        public DateTime LastUpdate { get; set; } = DateTime.MinValue;
    }
}